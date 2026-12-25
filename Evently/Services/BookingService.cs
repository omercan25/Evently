using System.Data;
using Evently.Data;
using Evently.Models;
using Microsoft.Data.SqlClient;

namespace Evently.Services;

/* Müşteri kaydı, koltuk satış kontrolü ve transaction tabanlı bilet satın alma işlemlerini yönetir.
   [OOP - Tek Sorumluluk İlkesi (SRP)]: Satın alma ve veritabanı transaction yönetimi bu sınıfta izole edilmiştir. */
public class BookingService
{
    public int SaveCustomer(Customer customer, SqlConnection connection, SqlTransaction transaction)
    {
        if (customer == null)
        {
            throw new ArgumentNullException(nameof(customer));
        }

        if (!customer.IsValid())
        {
            throw new ArgumentException("Geçerli bir ad soyad ve e-posta adresi giriniz.");
        }

        const string selectSql = "SELECT TOP 1 customer_id, full_name FROM customers WHERE email = @email";
        using (var selectCmd = new SqlCommand(selectSql, connection, transaction))
        {
            selectCmd.Parameters.AddWithValue("@email", customer.Email.Trim());
            using var reader = selectCmd.ExecuteReader();
            if (reader.Read())
            {
                int existingId = reader.GetInt32(reader.GetOrdinal("customer_id"));
                string existingName = reader.GetString(reader.GetOrdinal("full_name"));

                if (!string.Equals(existingName.Trim(), customer.FullName.Trim(), StringComparison.OrdinalIgnoreCase))
                {
                    throw new InvalidOperationException(
                        $"Bu e-posta adresi sistemde farklı bir ad soyad ('{existingName}') ile kayıtlıdır. Lütfen bilgilerinizi kontrol edin.");
                }

                customer.CustomerId = existingId;
                return existingId;
            }
        }

        const string insertSql = @"
            INSERT INTO customers (full_name, email)
            VALUES (@fullName, @email);
            SELECT CAST(SCOPE_IDENTITY() AS INT);";
        using var insertCmd = new SqlCommand(insertSql, connection, transaction);
        insertCmd.Parameters.AddWithValue("@fullName", customer.FullName.Trim());
        insertCmd.Parameters.AddWithValue("@email", customer.Email.Trim());

        int newId = Convert.ToInt32(insertCmd.ExecuteScalar());
        customer.CustomerId = newId;
        return newId;
    }

    public bool IsSeatSold(int seatId, SqlConnection connection, SqlTransaction transaction)
    {
        const string sql = "SELECT COUNT(1) FROM tickets WHERE seat_id = @seatId";
        using var command = new SqlCommand(sql, connection, transaction);
        command.Parameters.AddWithValue("@seatId", seatId);

        int count = Convert.ToInt32(command.ExecuteScalar());
        return count > 0;
    }

    public List<PurchasedTicketInfo> GetSoldTickets()
    {
        var tickets = new List<PurchasedTicketInfo>();
        const string sql = @"
            SELECT t.ticket_id, c.full_name, c.email, e.name AS event_name,
                   s.seat_number, s.ticket_type, t.final_price, t.purchase_date
            FROM tickets t
            INNER JOIN customers c ON t.customer_id = c.customer_id
            INNER JOIN seats s ON t.seat_id = s.seat_id
            INNER JOIN events e ON s.event_id = e.event_id
            ORDER BY t.purchase_date DESC, t.ticket_id DESC";

        using var connection = Database.GetConnection();
        connection.Open();
        using var command = new SqlCommand(sql, connection);
        using var reader = command.ExecuteReader();

        while (reader.Read())
        {
            tickets.Add(new PurchasedTicketInfo
            {
                TicketId = reader.GetInt32(reader.GetOrdinal("ticket_id")),
                CustomerName = reader.GetString(reader.GetOrdinal("full_name")),
                CustomerEmail = reader.GetString(reader.GetOrdinal("email")),
                EventName = reader.GetString(reader.GetOrdinal("event_name")),
                SeatNumber = reader.GetString(reader.GetOrdinal("seat_number")),
                TicketType = reader.GetString(reader.GetOrdinal("ticket_type")),
                FinalPrice = reader.GetDecimal(reader.GetOrdinal("final_price")),
                PurchaseDate = reader.GetDateTime(reader.GetOrdinal("purchase_date"))
            });
        }

        return tickets;
    }

    public bool CancelTicket(int ticketId)
    {
        if (ticketId <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(ticketId), "Geçersiz bilet numarası.");
        }

        using var connection = Database.GetConnection();
        connection.Open();
        using var transaction = connection.BeginTransaction(IsolationLevel.ReadCommitted);

        try
        {
            const string deleteSql = "DELETE FROM tickets WHERE ticket_id = @ticketId";
            using var command = new SqlCommand(deleteSql, connection, transaction);
            command.Parameters.AddWithValue("@ticketId", ticketId);

            int affectedRows = command.ExecuteNonQuery();
            if (affectedRows == 0)
            {
                throw new InvalidOperationException("İptal edilecek bilet veritabanında bulunamadı.");
            }

            transaction.Commit();
            return true;
        }
        catch
        {
            try
            {
                transaction.Rollback();
            }
            catch
            {
                // Bağlantı kopmuşsa rollback hatasını yut ve asıl hatayı fırlat
            }
            throw;
        }
    }

    public bool PurchaseTickets(Customer customer, Cart cart)
    {
        if (customer == null)
        {
            throw new ArgumentNullException(nameof(customer));
        }

        if (cart == null)
        {
            throw new ArgumentNullException(nameof(cart));
        }

        if (!customer.IsValid())
        {
            throw new ArgumentException("Lütfen geçerli bir ad soyad ve e-posta adresi giriniz.");
        }

        if (cart.TicketCount == 0)
        {
            throw new InvalidOperationException("Sepetinizde seçili koltuk bulunmamaktadır.");
        }

        if (cart.IsExpired())
        {
            throw new InvalidOperationException("Rezervasyon süreniz dolmuştur. Lütfen koltukları yeniden seçiniz.");
        }

        if (!cart.Event.IsUpcoming())
        {
            throw new InvalidOperationException("Geçmiş bir etkinlik için bilet satın alınamaz.");
        }

        using var connection = Database.GetConnection();
        connection.Open();
        using var transaction = connection.BeginTransaction(IsolationLevel.ReadCommitted);

        try
        {
            const string eventSql = "SELECT TOP 1 event_date FROM events WHERE event_id = @eventId";
            using (var eventCmd = new SqlCommand(eventSql, connection, transaction))
            {
                eventCmd.Parameters.AddWithValue("@eventId", cart.Event.EventId);
                object? result = eventCmd.ExecuteScalar();
                if (result == null)
                {
                    throw new InvalidOperationException("Seçilen etkinlik veritabanında bulunamadı.");
                }

                DateTime dbEventDate = Convert.ToDateTime(result);
                if (dbEventDate <= DateTime.Now)
                {
                    throw new InvalidOperationException("Etkinlik tarihi geçtiği için satın alma yapılamaz.");
                }
            }

            const string seatOwnerSql = "SELECT COUNT(1) FROM seats WHERE seat_id = @seatId AND event_id = @eventId";
            foreach (Ticket ticket in cart.Tickets)
            {
                using (var ownerCmd = new SqlCommand(seatOwnerSql, connection, transaction))
                {
                    ownerCmd.Parameters.AddWithValue("@seatId", ticket.Seat.SeatId);
                    ownerCmd.Parameters.AddWithValue("@eventId", cart.Event.EventId);
                    if (Convert.ToInt32(ownerCmd.ExecuteScalar()) == 0)
                    {
                        throw new InvalidOperationException($"Koltuk ({ticket.Seat.SeatNumber}) bu etkinliğe ait değil.");
                    }
                }

                if (IsSeatSold(ticket.Seat.SeatId, connection, transaction))
                {
                    throw new InvalidOperationException(
                        $"Koltuk ({ticket.Seat.SeatNumber}) az önce başka bir kullanıcı tarafından satın alındı.");
                }
            }

            int customerId = SaveCustomer(customer, connection, transaction);

            if (cart.IsExpired())
            {
                throw new InvalidOperationException("İşlem sırasında rezervasyon süreniz doldu.");
            }

            DateTime purchaseDate = DateTime.Now;
            const string insertTicketSql = @"
                INSERT INTO tickets (customer_id, seat_id, final_price, purchase_date)
                VALUES (@customerId, @seatId, @finalPrice, @purchaseDate)";

            foreach (Ticket ticket in cart.Tickets)
            {
                decimal finalPrice = cart.GetFinalTicketPrice(ticket);
                if (finalPrice <= 0)
                {
                    throw new ArgumentOutOfRangeException(nameof(finalPrice), "Bilet fiyatı sıfırdan büyük olmalıdır.");
                }

                using var ticketCmd = new SqlCommand(insertTicketSql, connection, transaction);
                ticketCmd.Parameters.AddWithValue("@customerId", customerId);
                ticketCmd.Parameters.AddWithValue("@seatId", ticket.Seat.SeatId);
                ticketCmd.Parameters.AddWithValue("@finalPrice", finalPrice);
                ticketCmd.Parameters.AddWithValue("@purchaseDate", purchaseDate);
                ticketCmd.ExecuteNonQuery();
            }

            transaction.Commit();
            return true;
        }
        catch (SqlException ex) when (ex.Number == 2627 || ex.Number == 2601)
        {
            transaction.Rollback();
            throw new InvalidOperationException("Seçtiğiniz koltuklardan biri az önce başka bir kullanıcı tarafından satın alındı.", ex);
        }
        catch
        {
            try
            {
                transaction.Rollback();
            }
            catch
            {
                // Bağlantı kopmuşsa rollback hatasını yut ve asıl hatayı fırlat
            }
            throw;
        }
    }
}
