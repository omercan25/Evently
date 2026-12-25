using Evently.Data;
using Evently.Enums;
using Evently.Models;
using Microsoft.Data.SqlClient;

namespace Evently.Services;

/* Etkinlik ve koltuk bilgilerinin Microsoft SQL Server veritabanından okunmasını sağlar.
   [OOP - Tek Sorumluluk İlkesi (SRP)]: SQL sorguları ve veritabanı okuma işlemleri arayüzden (Forms)
   tamamen ayrılarak bu servis sınıfında toplanmıştır */
public class EventService
{
    private const string BaseEventSelectSql = @"
        SELECT e.event_id, e.name, e.category, e.event_date, e.venue, e.hall,
               e.base_price, e.stage_position, e.map_width, e.map_height,
               COUNT(s.seat_id) AS capacity
        FROM events e
        LEFT JOIN seats s ON e.event_id = s.event_id";

    private const string EventGroupBySql = @"
        GROUP BY e.event_id, e.name, e.category, e.event_date, e.venue, e.hall,
                 e.base_price, e.stage_position, e.map_width, e.map_height";

    public List<Event> GetEvents()
    {
        var events = new List<Event>();
        string sql = $"{BaseEventSelectSql} {EventGroupBySql} ORDER BY e.event_date ASC";

        using var connection = Database.GetConnection();
        connection.Open();
        using var command = new SqlCommand(sql, connection);
        using var reader = command.ExecuteReader();

        while (reader.Read())
        {
            events.Add(MapEvent(reader));
        }

        return events;
    }

    public Event? GetEventById(int eventId)
    {
        if (eventId <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(eventId), "Etkinlik ID sıfırdan büyük olmalıdır.");
        }

        string sql = $"{BaseEventSelectSql} WHERE e.event_id = @eventId {EventGroupBySql}";

        using var connection = Database.GetConnection();
        connection.Open();
        using var command = new SqlCommand(sql, connection);
        command.Parameters.AddWithValue("@eventId", eventId);

        using var reader = command.ExecuteReader();
        return reader.Read() ? MapEvent(reader) : null;
    }

    public List<Seat> GetSeats(int eventId)
    {
        if (eventId <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(eventId), "Etkinlik ID sıfırdan büyük olmalıdır.");
        }

        var seats = new List<Seat>();
        const string sql = @"
            SELECT s.seat_id, s.event_id, s.seat_number, s.block_name, s.row_number,
                   s.ticket_type, s.position_x, s.position_y, s.rotation_angle,
                   CASE WHEN t.ticket_id IS NOT NULL THEN 1 ELSE 0 END AS is_sold
            FROM seats s
            LEFT JOIN tickets t ON s.seat_id = t.seat_id
            WHERE s.event_id = @eventId
            ORDER BY s.row_number ASC, s.seat_id ASC";

        using var connection = Database.GetConnection();
        connection.Open();
        using var command = new SqlCommand(sql, connection);
        command.Parameters.AddWithValue("@eventId", eventId);

        using var reader = command.ExecuteReader();
        while (reader.Read())
        {
            var seat = new Seat
            {
                SeatId = reader.GetInt32(reader.GetOrdinal("seat_id")),
                EventId = reader.GetInt32(reader.GetOrdinal("event_id")),
                SeatNumber = reader.GetString(reader.GetOrdinal("seat_number")),
                BlockName = reader.GetString(reader.GetOrdinal("block_name")),
                RowNumber = reader.GetInt32(reader.GetOrdinal("row_number")),
                Type = Enum.Parse<TicketType>(reader.GetString(reader.GetOrdinal("ticket_type")), ignoreCase: true),
                PositionX = reader.GetInt32(reader.GetOrdinal("position_x")),
                PositionY = reader.GetInt32(reader.GetOrdinal("position_y")),
                RotationAngle = reader.GetFloat(reader.GetOrdinal("rotation_angle"))
            };

            if (reader.GetInt32(reader.GetOrdinal("is_sold")) == 1)
            {
                seat.Sell();
            }

            seats.Add(seat);
        }

        return seats;
    }

    public List<Event> SearchEvents(string keyword)
    {
        if (string.IsNullOrWhiteSpace(keyword))
        {
            return GetEvents();
        }

        var events = new List<Event>();
        string sql = $@"
            {BaseEventSelectSql}
            WHERE e.name LIKE @keyword OR e.venue LIKE @keyword OR e.hall LIKE @keyword
            {EventGroupBySql}
            ORDER BY e.event_date ASC";

        using var connection = Database.GetConnection();
        connection.Open();
        using var command = new SqlCommand(sql, connection);
        command.Parameters.AddWithValue("@keyword", $"%{keyword.Trim()}%");

        using var reader = command.ExecuteReader();
        while (reader.Read())
        {
            events.Add(MapEvent(reader));
        }

        return events;
    }

    public List<Event> FilterByCategory(string category)
    {
        if (string.IsNullOrWhiteSpace(category) || category == "Tümü")
        {
            return GetEvents();
        }

        var events = new List<Event>();
        string sql = $@"
            {BaseEventSelectSql}
            WHERE e.category = @category
            {EventGroupBySql}
            ORDER BY e.event_date ASC";

        using var connection = Database.GetConnection();
        connection.Open();
        using var command = new SqlCommand(sql, connection);
        command.Parameters.AddWithValue("@category", category.Trim());

        using var reader = command.ExecuteReader();
        while (reader.Read())
        {
            events.Add(MapEvent(reader));
        }

        return events;
    }

    private static Event MapEvent(SqlDataReader reader)
    {
        return new Event
        {
            EventId = reader.GetInt32(reader.GetOrdinal("event_id")),
            Name = reader.GetString(reader.GetOrdinal("name")),
            Category = reader.GetString(reader.GetOrdinal("category")),
            EventDate = reader.GetDateTime(reader.GetOrdinal("event_date")),
            Venue = reader.GetString(reader.GetOrdinal("venue")),
            Hall = reader.GetString(reader.GetOrdinal("hall")),
            BasePrice = reader.GetDecimal(reader.GetOrdinal("base_price")),
            StagePosition = reader.GetString(reader.GetOrdinal("stage_position")),
            MapWidth = reader.GetInt32(reader.GetOrdinal("map_width")),
            MapHeight = reader.GetInt32(reader.GetOrdinal("map_height")),
            Capacity = reader.GetInt32(reader.GetOrdinal("capacity"))
        };
    }
}
