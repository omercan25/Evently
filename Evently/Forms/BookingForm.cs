using Evently.Enums;
using Evently.Models;
using Evently.Services;
using Microsoft.Data.SqlClient;

namespace Evently.Forms;

public partial class BookingForm : Form
{
    private readonly Event _event = null!;
    private readonly EventService _eventService = new();
    private readonly BookingService _bookingService = new();
    private readonly Cart _cart = null!;
    private List<Seat> _seats = new();

    public BookingForm()
    {
        InitializeComponent();
    }

    public BookingForm(Event eventItem)
    {
        _event = eventItem ?? throw new ArgumentNullException(nameof(eventItem));
        _cart = new Cart(_event);
        InitializeComponent();
        BuildLegend();
    }

    private void BookingForm_Load(object? sender, EventArgs e)
    {
        lblEventName.Text = _event.Name;
        lblEventDate.Text = $"Tarih: {_event.EventDate:dd.MM.yyyy HH:mm}";
        lblVenue.Text = $"Mekân: {_event.Venue} ({_event.Hall})";

        LoadSeatsAndRefresh();
    }

    private void BuildLegend()
    {
        pnlLegend.Controls.Clear();
        var items = new (string Label, Color Color)[]
        {
            ("Boş VIP", Color.FromArgb(242, 183, 5)),
            ("Boş Normal", Color.FromArgb(43, 108, 176)),
            ("Seçilen", Color.FromArgb(47, 133, 90)),
            ("Satılmış", Color.FromArgb(160, 174, 192))
        };

        int x = 18;
        foreach (var (text, color) in items)
        {
            var box = new Panel
            {
                BackColor = color,
                Size = new Size(18, 18),
                Location = new Point(x, 14)
            };
            var lbl = new Label
            {
                Text = text,
                AutoSize = true,
                Font = new Font("Segoe UI", 9.5F),
                ForeColor = Color.FromArgb(50, 50, 50),
                Location = new Point(x + 24, 14)
            };
            pnlLegend.Controls.Add(box);
            pnlLegend.Controls.Add(lbl);
            x += 130;
        }
    }

    private void LoadSeatsAndRefresh()
    {
        try
        {
            _seats = _eventService.GetSeats(_event.EventId);
            seatMap.LoadMap(_event, _seats);
            UpdateSeatCounters();
            UpdateCartSummary();
        }
        catch (Exception ex)
        {
            MessageBox.Show(
                $"Salon koltukları yüklenirken hata oluştu:\n{ex.Message}",
                "Hata",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
        }
    }

    private void seatMap_SeatClicked(object? sender, Seat clickedSeat)
    {
        try
        {
            if (clickedSeat.Status == SeatStatus.Sold)
            {
                MessageBox.Show(
                    "Bu koltuk zaten satılmış olduğu için seçilemez.",
                    "Koltuk Satılmış",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
                return;
            }

            if (clickedSeat.Status == SeatStatus.Locked)
            {
                _cart.RemoveTicket(clickedSeat.SeatId);
                clickedSeat.Release();

                if (_cart.TicketCount == 0)
                {
                    reservationTimer.Stop();
                }
            }
            else
            {
                // [OOP - Çok Biçimlilik (Polymorphism)]: Koltuğun türüne göre VipTicket veya NormalTicket
                // nesnesi oluşturulur ancak ortak üst sınıf olan 'Ticket' referansıyla sepete eklenir.
                Ticket ticket = clickedSeat.Type == TicketType.VIP
                    ? new VipTicket(clickedSeat, _event.BasePrice)
                    : new NormalTicket(clickedSeat, _event.BasePrice);

                _cart.AddTicket(ticket);
                clickedSeat.Lock();

                if (!reservationTimer.Enabled)
                {
                    reservationTimer.Start();
                }
            }

            seatMap.RefreshMap();
            UpdateSeatCounters();
            UpdateCartSummary();
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message, "Koltuk Seçimi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }

    private void UpdateSeatCounters()
    {
        int total = _seats.Count;
        int sold = _seats.Count(s => s.Status == SeatStatus.Sold);
        int available = total - sold;

        lblCapacity.Text = $"Kapasite: {total}";
        lblAvailableSeats.Text = $"Boş: {available}";
        lblSoldSeats.Text = $"Satılan: {sold}";
    }

    private void UpdateCartSummary()
    {
        lstSelectedSeats.Items.Clear();
        foreach (Ticket ticket in _cart.Tickets)
        {
            decimal finalPrice = _cart.GetFinalTicketPrice(ticket);
            lstSelectedSeats.Items.Add(
                $"{ticket.Seat.SeatNumber} ({ticket.Seat.BlockName} Blok, Sıra {ticket.Seat.RowNumber}) - {ticket.Seat.Type} - {finalPrice:N2} TL");
        }

        lblTicketCount.Text = $"Seçili Bilet: {_cart.TicketCount}";
        lblSubtotal.Text = $"Ara Toplam: {_cart.CalculateSubtotal():N2} TL";
        lblDiscount.Text = $"Erken Rezervasyon İndirimi: -{_cart.CalculateDiscount():N2} TL";
        lblTotalPrice.Text = $"Toplam: {_cart.CalculateTotal():N2} TL";

        UpdateRemainingTimeLabel();
    }

    private void UpdateRemainingTimeLabel()
    {
        if (_cart.TicketCount == 0 || !_cart.ExpiresAt.HasValue)
        {
            lblRemainingTime.Text = "Kalan Süre: --:--";
            return;
        }

        TimeSpan remaining = _cart.GetRemainingTime();
        lblRemainingTime.Text = $"Kalan Süre: {remaining.Minutes:D2}:{remaining.Seconds:D2}";
    }

    private void reservationTimer_Tick(object? sender, EventArgs e)
    {
        if (_cart.IsExpired())
        {
            reservationTimer.Stop();
            ReleaseCartSeats();
            _cart.Clear();
            seatMap.RefreshMap();
            UpdateSeatCounters();
            UpdateCartSummary();

            MessageBox.Show(
                "2 dakikalık rezervasyon süreniz dolduğu için seçili koltuklar serbest bırakıldı.",
                "Süre Doldu",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning);
            return;
        }

        UpdateRemainingTimeLabel();
    }

    private void ReleaseCartSeats()
    {
        foreach (Ticket ticket in _cart.Tickets)
        {
            if (ticket.Seat.Status == SeatStatus.Locked)
            {
                ticket.Seat.Release();
            }
        }
    }

    private void btnClear_Click(object? sender, EventArgs e)
    {
        reservationTimer.Stop();
        ReleaseCartSeats();
        _cart.Clear();
        seatMap.RefreshMap();
        UpdateSeatCounters();
        UpdateCartSummary();
    }

    private void btnPurchase_Click(object? sender, EventArgs e)
    {
        var customer = new Customer(txtFullName.Text, txtEmail.Text);
        if (!customer.IsValid())
        {
            MessageBox.Show(
                "Lütfen geçerli bir ad soyad ve e-posta adresi giriniz.",
                "Geçersiz Müşteri Bilgisi",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning);
            return;
        }

        if (_cart.TicketCount == 0)
        {
            MessageBox.Show(
                "Satın alma işlemi için en az bir koltuk seçmelisiniz.",
                "Sepet Boş",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning);
            return;
        }

        if (_cart.IsExpired())
        {
            reservationTimer.Stop();
            ReleaseCartSeats();
            _cart.Clear();
            seatMap.RefreshMap();
            UpdateCartSummary();

            MessageBox.Show(
                "Rezervasyon süreniz dolmuştur. Lütfen koltukları yeniden seçiniz.",
                "Süre Doldu",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning);
            return;
        }

        SetControlsEnabled(false);

        try
        {
            bool success = _bookingService.PurchaseTickets(customer, _cart);
            if (success)
            {
                foreach (Ticket ticket in _cart.Tickets)
                {
                    ticket.Seat.Sell();
                }

                decimal paidTotal = _cart.CalculateTotal();
                int ticketCount = _cart.TicketCount;

                reservationTimer.Stop();
                _cart.Clear();
                seatMap.RefreshMap();
                UpdateSeatCounters();
                UpdateCartSummary();

                MessageBox.Show(
                    $"Satın alma işlemi başarıyla tamamlandı!\n\nBilet Adedi: {ticketCount}\nÖdenen Tutar: {paidTotal:N2} TL",
                    "Satın Alma Başarılı",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
        }
        catch (SqlException ex)
        {
            MessageBox.Show(
                $"Veritabanı işlemi sırasında hata oluştu:\n{ex.Message}",
                "Veritabanı Hatası",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
        }
        catch (Exception ex)
        {
            MessageBox.Show(
                ex.Message,
                "Satın Alma Hatası",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning);
        }
        finally
        {
            SetControlsEnabled(true);
        }
    }

    private void SetControlsEnabled(bool enabled)
    {
        btnPurchase.Enabled = enabled;
        btnClear.Enabled = enabled;
        btnBack.Enabled = enabled;
        seatMap.Enabled = enabled;
        txtFullName.Enabled = enabled;
        txtEmail.Enabled = enabled;
    }

    private void btnBack_Click(object? sender, EventArgs e)
    {
        Close();
    }

    private void BookingForm_FormClosing(object? sender, FormClosingEventArgs e)
    {
        reservationTimer.Stop();
        ReleaseCartSeats();
        _cart.Clear();
    }

    private void lblSoldSeats_Click(object sender, EventArgs e)
    {

    }

    private void lblCapacity_Click(object sender, EventArgs e)
    {

    }
}
