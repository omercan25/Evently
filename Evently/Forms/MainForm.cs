using Evently.Models;
using Evently.Services;
using Microsoft.Data.SqlClient;

namespace Evently.Forms;

public partial class MainForm : Form
{
    private readonly EventService _eventService = new();
    private readonly BookingService _bookingService = new();
    private readonly (Panel Card, int EventId, Label NameLabel, Label MetaLabel, Label VenueLabel, Label PriceLabel)[] _eventCards;

    private List<Event> _allEvents = new();
    private List<PurchasedTicketInfo> _soldTickets = new();
    private Event? _selectedEvent;
    private Panel? _selectedCard;

    public MainForm()
    {
        InitializeComponent();

        _eventCards =
        [
            (cardRammstein, 1, lblRammsteinName, lblRammsteinMeta, lblRammsteinVenue, lblRammsteinPrice),
            (cardHamlet, 2, lblHamletName, lblHamletMeta, lblHamletVenue, lblHamletPrice),
            (cardTech27, 3, lblTech27Name, lblTech27Meta, lblTech27Venue, lblTech27Price),
            (cardCaz, 4, lblCazName, lblCazMeta, lblCazVenue, lblCazPrice),
            (cardAleksandrov, 5, lblAleksandrovName, lblAleksandrovMeta, lblAleksandrovVenue, lblAleksandrovPrice),
            (cardTolgshow, 6, lblTolgshowName, lblTolgshowMeta, lblTolgshowVenue, lblTolgshowPrice)
        ];

        RegisterCardEvents();
        ConfigureSoldTicketsColumns();
    }

    private void MainForm_Load(object? sender, EventArgs e)
    {
        LoadDataFromDatabase();
    }

    private void RegisterCardEvents()
    {
        foreach (var item in _eventCards)
        {
            Panel card = item.Card;

            void SelectThisCard(object? s, EventArgs e)
            {
                SelectCard(card);
            }

            void OpenThisCard(object? s, EventArgs e)
            {
                SelectCard(card);
                OpenSelectedEvent();
            }

            card.Click += SelectThisCard;
            card.DoubleClick += OpenThisCard;

            foreach (Control child in card.Controls)
            {
                child.Cursor = Cursors.Hand;
                child.Click += SelectThisCard;
                child.DoubleClick += OpenThisCard;
            }
        }
    }

    private void SelectCard(Panel card)
    {
        if (_selectedCard != null)
        {
            _selectedCard.BackColor = Color.White;
        }

        _selectedCard = card;
        _selectedEvent = card.Tag as Event;
        card.BackColor = Color.FromArgb(228, 238, 248);
    }

    private void BindEventsToCards()
    {
        foreach (var item in _eventCards)
        {
            Event? matchedEvent = _allEvents.FirstOrDefault(e => e.EventId == item.EventId)
                ?? _allEvents.FirstOrDefault(e => string.Equals(e.Name, item.NameLabel.Text, StringComparison.OrdinalIgnoreCase));

            item.Card.Tag = matchedEvent;

            if (matchedEvent != null)
            {
                matchedEvent.Name = item.NameLabel.Text;
                item.MetaLabel.Text = $"{matchedEvent.Category}  |  {matchedEvent.EventDate:dd.MM.yyyy HH:mm}";
                item.VenueLabel.Text = matchedEvent.Venue;
                item.PriceLabel.Text = $"Başlangıç: {matchedEvent.BasePrice:N2} TL";
            }
        }

        if (_selectedCard != null)
        {
            _selectedEvent = _selectedCard.Tag as Event;
        }
    }

    private void ConfigureSoldTicketsColumns()
    {
        dgvSoldTickets.AutoGenerateColumns = false;
        dgvSoldTickets.Columns.Clear();

        dgvSoldTickets.Columns.Add(new DataGridViewTextBoxColumn
        {
            DataPropertyName = nameof(PurchasedTicketInfo.TicketId),
            HeaderText = "Bilet No",
            FillWeight = 8
        });
        dgvSoldTickets.Columns.Add(new DataGridViewTextBoxColumn
        {
            DataPropertyName = nameof(PurchasedTicketInfo.CustomerName),
            HeaderText = "Müşteri",
            FillWeight = 18
        });
        dgvSoldTickets.Columns.Add(new DataGridViewTextBoxColumn
        {
            DataPropertyName = nameof(PurchasedTicketInfo.CustomerEmail),
            HeaderText = "E-posta",
            FillWeight = 20
        });
        dgvSoldTickets.Columns.Add(new DataGridViewTextBoxColumn
        {
            DataPropertyName = nameof(PurchasedTicketInfo.EventName),
            HeaderText = "Etkinlik",
            FillWeight = 18
        });
        dgvSoldTickets.Columns.Add(new DataGridViewTextBoxColumn
        {
            DataPropertyName = nameof(PurchasedTicketInfo.SeatNumber),
            HeaderText = "Koltuk",
            FillWeight = 9
        });
        dgvSoldTickets.Columns.Add(new DataGridViewTextBoxColumn
        {
            DataPropertyName = nameof(PurchasedTicketInfo.TicketType),
            HeaderText = "Tür",
            FillWeight = 8
        });
        dgvSoldTickets.Columns.Add(new DataGridViewTextBoxColumn
        {
            DataPropertyName = nameof(PurchasedTicketInfo.FinalPrice),
            HeaderText = "Ödenen Tutar",
            FillWeight = 11,
            DefaultCellStyle = new DataGridViewCellStyle { Format = "N2" }
        });
        dgvSoldTickets.Columns.Add(new DataGridViewTextBoxColumn
        {
            DataPropertyName = nameof(PurchasedTicketInfo.PurchaseDate),
            HeaderText = "Satın Alma Tarihi",
            FillWeight = 16,
            DefaultCellStyle = new DataGridViewCellStyle { Format = "dd.MM.yyyy HH:mm" }
        });
    }

    private void LoadDataFromDatabase()
    {
        try
        {
            _allEvents = _eventService.GetEvents();
            _soldTickets = _bookingService.GetSoldTickets();

            BindEventsToCards();
            dgvSoldTickets.DataSource = _soldTickets;
        }
        catch (SqlException ex)
        {
            MessageBox.Show(
                $"SQL Server veritabanına bağlanılırken hata oluştu:\n{ex.Message}",
                "Veritabanı Hatası",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
        }
        catch (Exception ex)
        {
            MessageBox.Show(
                $"Veriler yüklenirken bir hata oluştu:\n{ex.Message}",
                "Hata",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
        }
    }

    private void tabMain_SelectedIndexChanged(object? sender, EventArgs e)
    {
        bool isSoldTicketsTab = tabMain.SelectedTab == tabSoldTickets;

        btnSelectEvent.Visible = !isSoldTicketsTab;
        btnCancelTicket.Visible = isSoldTicketsTab;
    }

    private void btnSelectEvent_Click(object? sender, EventArgs e)
    {
        OpenSelectedEvent();
    }

    private void btnCancelTicket_Click(object? sender, EventArgs e)
    {
        if (dgvSoldTickets.CurrentRow?.DataBoundItem is not PurchasedTicketInfo selectedTicket)
        {
            MessageBox.Show(
                "Lütfen iptal etmek istediğiniz bileti listeden seçiniz.",
                "Uyarı",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning);
            return;
        }

        DialogResult confirm = MessageBox.Show(
            $"Aşağıdaki bileti iptal etmek istediğinizden emin misiniz?\n\n" +
            $"Bilet No: {selectedTicket.TicketId}\n" +
            $"Müşteri: {selectedTicket.CustomerName}\n" +
            $"Etkinlik: {selectedTicket.EventName}\n" +
            $"Koltuk: {selectedTicket.SeatNumber} ({selectedTicket.TicketType})\n" +
            $"Tutar: {selectedTicket.FinalPrice:N2} TL\n\n" +
            $"Onayladığınızda bilet silinecek ve koltuk tekrar satışa açılacaktır.",
            "Bilet İptal Onayı",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Question);

        if (confirm != DialogResult.Yes)
        {
            return;
        }

        try
        {
            if (_bookingService.CancelTicket(selectedTicket.TicketId))
            {
                LoadDataFromDatabase();
                MessageBox.Show(
                    "Bilet başarıyla iptal edildi. İlgili koltuk tekrar satılabilir duruma getirildi.",
                    "İptal Tamamlandı",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
        }
        catch (SqlException ex)
        {
            MessageBox.Show(
                $"Bilet iptal edilirken veritabanı hatası oluştu:\n{ex.Message}",
                "Veritabanı Hatası",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
        }
        catch (Exception ex)
        {
            MessageBox.Show(
                ex.Message,
                "İptal Hatası",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning);
        }
    }

    private void OpenSelectedEvent()
    {
        if (_selectedEvent == null)
        {
            MessageBox.Show(
                "Lütfen koltuk seçimi yapmak için listeden bir etkinlik seçiniz.",
                "Uyarı",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning);
            return;
        }

        if (!_selectedEvent.IsUpcoming())
        {
            MessageBox.Show(
                "Geçmiş tarihli etkinlikler için bilet satın alma işlemi yapılamaz.",
                "Etkinlik Geçmiş",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning);
            return;
        }

        using var bookingForm = new BookingForm(_selectedEvent);
        Hide();
        bookingForm.ShowDialog(this);
        Show();
        LoadDataFromDatabase();
    }

    private void flpEvents_Paint(object? sender, PaintEventArgs e)
    {
    }
}
