using Evently.Models;
using Evently.Services;
using Microsoft.Data.SqlClient;

namespace Evently.Forms;

public partial class MainForm : Form
{
    private readonly EventService _eventService = new();
    private readonly BookingService _bookingService = new();
    private List<Event> _allEvents = new();
    private List<PurchasedTicketInfo> _soldTickets = new();
    private Event? _selectedEvent;
    private Panel? _selectedCard;

    public MainForm()
    {
        InitializeComponent();
        ConfigureSoldTicketsColumns();
    }

    private void MainForm_Load(object? sender, EventArgs e)
    {
        LoadDataFromDatabase();
    }

    private static string? GetEventImagePath(string eventName)
    {
        string? fileName = eventName.Trim().ToLowerInvariant() switch
        {
            "hamlet" => "hamlet.png",
            "caz gecesi" => "caz_gecesi.png",
            "tolgshow" => "tolgshow.png",
            "rammstein" => "rammstein.png",
            "aleksandrov rus kızılordu korosu" => "aleksandrov_kizil_ordu_korosu.png",
            "tech'27 : ai age" => "teknoloji_zirvesi.png",
            _ => null
        };

        if (fileName == null)
        {
            return null;
        }

        string relativePath = Path.Combine(AppContext.BaseDirectory, "Images", fileName);
        return File.Exists(relativePath) ? relativePath : null;
    }

    private void RenderEventCards(List<Event> events)
    {
        foreach (Control oldControl in flpEvents.Controls)
        {
            oldControl.Dispose();
        }

        flpEvents.Controls.Clear();
        _selectedEvent = null;
        _selectedCard = null;

        foreach (Event eventItem in events)
        {
            var card = new Panel
            {
                Width = 270,
                Height = 258,
                Margin = new Padding(8),
                BackColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle,
                Cursor = Cursors.Hand,
                Tag = eventItem
            };

            var picCover = new PictureBox
            {
                Location = new Point(8, 8),
                Size = new Size(252, 142),
                SizeMode = PictureBoxSizeMode.Zoom,
                BackColor = Color.FromArgb(240, 242, 245),
                Cursor = Cursors.Hand
            };

            string? imagePath = GetEventImagePath(eventItem.Name);
            if (imagePath != null)
            {
                using var stream = new FileStream(imagePath, FileMode.Open, FileAccess.Read);
                picCover.Image = Image.FromStream(stream);
            }

            var lblName = new Label
            {
                Text = eventItem.Name,
                Font = new Font("Segoe UI", 11F, FontStyle.Bold),
                ForeColor = Color.FromArgb(38, 60, 88),
                Location = new Point(8, 156),
                Size = new Size(252, 24),
                AutoEllipsis = true,
                Cursor = Cursors.Hand
            };

            var lblMeta = new Label
            {
                Text = $"{eventItem.Category}  |  {eventItem.EventDate:dd.MM.yyyy HH:mm}",
                Font = new Font("Segoe UI", 9F),
                ForeColor = Color.FromArgb(90, 90, 90),
                Location = new Point(8, 182),
                Size = new Size(252, 20),
                AutoEllipsis = true,
                Cursor = Cursors.Hand
            };

            var lblVenue = new Label
            {
                Text = eventItem.Venue,
                Font = new Font("Segoe UI", 9F),
                ForeColor = Color.FromArgb(90, 90, 90),
                Location = new Point(8, 202),
                Size = new Size(252, 20),
                AutoEllipsis = true,
                Cursor = Cursors.Hand
            };

            var lblPrice = new Label
            {
                Text = $"Başlangıç: {eventItem.BasePrice:N2} TL",
                Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
                ForeColor = Color.FromArgb(47, 133, 90),
                Location = new Point(8, 226),
                Size = new Size(252, 22),
                Cursor = Cursors.Hand
            };

            void SelectThisCard(object? s, EventArgs e)
            {
                if (_selectedCard != null)
                {
                    _selectedCard.BackColor = Color.White;
                }

                _selectedCard = card;
                _selectedEvent = eventItem;
                card.BackColor = Color.FromArgb(228, 238, 248);
            }

            void OpenThisCard(object? s, EventArgs e)
            {
                SelectThisCard(s, e);
                OpenSelectedEvent();
            }

            card.Click += SelectThisCard;
            card.DoubleClick += OpenThisCard;
            foreach (Control child in new Control[] { picCover, lblName, lblMeta, lblVenue, lblPrice })
            {
                child.Click += SelectThisCard;
                child.DoubleClick += OpenThisCard;
                card.Controls.Add(child);
            }

            flpEvents.Controls.Add(card);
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

            PopulateCategories();
            ApplyFilters();
            ApplySoldTicketFilter();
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

    private void PopulateCategories()
    {
        cmbCategory.SelectedIndexChanged -= cmbCategory_SelectedIndexChanged;
        cmbCategory.Items.Clear();
        cmbCategory.Items.Add("Tümü");

        foreach (string category in _allEvents.Select(e => e.Category).Distinct().OrderBy(c => c))
        {
            cmbCategory.Items.Add(category);
        }

        cmbCategory.SelectedIndex = 0;
        cmbCategory.SelectedIndexChanged += cmbCategory_SelectedIndexChanged;
    }

    private void ApplyFilters()
    {
        string selectedCategory = cmbCategory.SelectedItem?.ToString() ?? "Tümü";

        IEnumerable<Event> filtered = _allEvents;

        if (!string.IsNullOrWhiteSpace(selectedCategory) && selectedCategory != "Tümü")
        {
            filtered = filtered.Where(e => string.Equals(e.Category, selectedCategory, StringComparison.OrdinalIgnoreCase));
        }

        List<Event> result = filtered.ToList();
        RenderEventCards(result);
    }

    private void ApplySoldTicketFilter()
    {
        string keyword = txtTicketSearch.Text.Trim();

        IEnumerable<PurchasedTicketInfo> filtered = _soldTickets;
        if (!string.IsNullOrWhiteSpace(keyword))
        {
            filtered = filtered.Where(t =>
                t.TicketId.ToString().Contains(keyword, StringComparison.OrdinalIgnoreCase) ||
                t.CustomerName.Contains(keyword, StringComparison.OrdinalIgnoreCase) ||
                t.CustomerEmail.Contains(keyword, StringComparison.OrdinalIgnoreCase) ||
                t.EventName.Contains(keyword, StringComparison.OrdinalIgnoreCase) ||
                t.SeatNumber.Contains(keyword, StringComparison.OrdinalIgnoreCase) ||
                t.TicketType.Contains(keyword, StringComparison.OrdinalIgnoreCase));
        }

        dgvSoldTickets.DataSource = filtered.ToList();
    }

    private void txtTicketSearch_TextChanged(object? sender, EventArgs e)
    {
        ApplySoldTicketFilter();
    }

    private void cmbCategory_SelectedIndexChanged(object? sender, EventArgs e)
    {
        ApplyFilters();
    }
    private void tabMain_SelectedIndexChanged(object? sender, EventArgs e)
    {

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

    private void flpEvents_Paint(object sender, PaintEventArgs e)
    {

    }
}
