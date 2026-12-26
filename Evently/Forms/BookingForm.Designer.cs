using Evently.Controls;

namespace Evently.Forms;

partial class BookingForm
{
    private System.ComponentModel.IContainer components = null!;

    private Panel pnlHeader = null!;
    private Panel pnlSeatStats = null!;
    private Button btnBack = null!;
    private Label lblEventName = null!;
    private Label lblEventDate = null!;
    private Label lblVenue = null!;
    private Label lblCapacity = null!;
    private Label lblAvailableSeats = null!;
    private Label lblSoldSeats = null!;

    private Panel pnlLeft = null!;
    private SeatMapControl seatMap = null!;
    private Panel pnlLegend = null!;

    private Panel pnlRight = null!;
    private Label lblCartTitle = null!;
    private Label lblRemainingTime = null!;
    private Label lblTicketCount = null!;
    private ListBox lstSelectedSeats = null!;
    private Label lblSubtotal = null!;
    private Label lblDiscount = null!;
    private Label lblTotalPrice = null!;
    private Label lblCustomerTitle = null!;
    private Label lblFullName = null!;
    private TextBox txtFullName = null!;
    private Label lblEmail = null!;
    private TextBox txtEmail = null!;
    private Button btnClear = null!;
    private Button btnPurchase = null!;
    private System.Windows.Forms.Timer reservationTimer = null!;

    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null))
        {
            components.Dispose();
        }
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        components = new System.ComponentModel.Container();
        pnlHeader = new Panel();
        lblVenue = new Label();
        lblEventDate = new Label();
        lblEventName = new Label();
        btnBack = new Button();
        pnlSeatStats = new Panel();
        lblSoldSeats = new Label();
        lblAvailableSeats = new Label();
        lblCapacity = new Label();
        pnlLeft = new Panel();
        seatMap = new SeatMapControl();
        pnlLegend = new Panel();
        pnlRight = new Panel();
        btnPurchase = new Button();
        btnClear = new Button();
        txtEmail = new TextBox();
        lblEmail = new Label();
        txtFullName = new TextBox();
        lblFullName = new Label();
        lblCustomerTitle = new Label();
        lblTotalPrice = new Label();
        lblDiscount = new Label();
        lblSubtotal = new Label();
        lstSelectedSeats = new ListBox();
        lblTicketCount = new Label();
        lblRemainingTime = new Label();
        lblCartTitle = new Label();
        reservationTimer = new System.Windows.Forms.Timer(components);
        pnlHeader.SuspendLayout();
        pnlSeatStats.SuspendLayout();
        pnlLeft.SuspendLayout();
        pnlRight.SuspendLayout();
        SuspendLayout();
        // 
        // pnlHeader
        // 
        pnlHeader.BackColor = Color.FromArgb(255, 128, 0);
        pnlHeader.Controls.Add(lblVenue);
        pnlHeader.Controls.Add(lblEventDate);
        pnlHeader.Controls.Add(lblEventName);
        pnlHeader.Controls.Add(btnBack);
        pnlHeader.Dock = DockStyle.Top;
        pnlHeader.Location = new Point(0, 0);
        pnlHeader.Margin = new Padding(3, 4, 3, 4);
        pnlHeader.Name = "pnlHeader";
        pnlHeader.Size = new Size(1314, 123);
        pnlHeader.TabIndex = 2;
        // 
        // lblVenue
        // 
        lblVenue.AutoSize = true;
        lblVenue.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 162);
        lblVenue.ForeColor = Color.FromArgb(220, 230, 240);
        lblVenue.Location = new Point(389, 61);
        lblVenue.Name = "lblVenue";
        lblVenue.Size = new Size(126, 23);
        lblVenue.TabIndex = 3;
        lblVenue.Text = "Mekân / Salon";
        // 
        // lblEventDate
        // 
        lblEventDate.AutoSize = true;
        lblEventDate.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 162);
        lblEventDate.ForeColor = Color.FromArgb(220, 230, 240);
        lblEventDate.Location = new Point(146, 61);
        lblEventDate.Name = "lblEventDate";
        lblEventDate.Size = new Size(50, 23);
        lblEventDate.TabIndex = 4;
        lblEventDate.Text = "Tarih";
        // 
        // lblEventName
        // 
        lblEventName.AutoSize = true;
        lblEventName.Font = new Font("Segoe UI", 15F, FontStyle.Bold);
        lblEventName.ForeColor = Color.White;
        lblEventName.Location = new Point(144, 16);
        lblEventName.Name = "lblEventName";
        lblEventName.Size = new Size(149, 35);
        lblEventName.TabIndex = 5;
        lblEventName.Text = "Etkinlik Adı";
        // 
        // btnBack
        // 
        btnBack.BackColor = Color.FromArgb(255, 128, 0);
        btnBack.FlatAppearance.BorderSize = 0;
        btnBack.FlatStyle = FlatStyle.Flat;
        btnBack.Font = new Font("Segoe UI", 32F, FontStyle.Bold);
        btnBack.ForeColor = Color.White;
        btnBack.Location = new Point(0, 0);
        btnBack.Margin = new Padding(3, 4, 3, 4);
        btnBack.Name = "btnBack";
        btnBack.Size = new Size(123, 123);
        btnBack.TabIndex = 6;
        btnBack.Text = "← ";
        btnBack.UseVisualStyleBackColor = false;
        btnBack.Click += btnBack_Click;
        // 
        // pnlSeatStats
        // 
        pnlSeatStats.BackColor = Color.FromArgb(255, 128, 0);
        pnlSeatStats.Controls.Add(lblSoldSeats);
        pnlSeatStats.Controls.Add(lblAvailableSeats);
        pnlSeatStats.Controls.Add(lblCapacity);
        pnlSeatStats.Dock = DockStyle.Bottom;
        pnlSeatStats.Location = new Point(18, 795);
        pnlSeatStats.Margin = new Padding(3, 4, 3, 4);
        pnlSeatStats.Name = "pnlSeatStats";
        pnlSeatStats.Size = new Size(889, 61);
        pnlSeatStats.TabIndex = 0;
        // 
        // lblSoldSeats
        // 
        lblSoldSeats.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
        lblSoldSeats.ForeColor = Color.Maroon;
        lblSoldSeats.Location = new Point(369, 4);
        lblSoldSeats.Name = "lblSoldSeats";
        lblSoldSeats.Size = new Size(177, 46);
        lblSoldSeats.TabIndex = 0;
        lblSoldSeats.Text = "Satılan: 0";
        lblSoldSeats.TextAlign = ContentAlignment.MiddleRight;
        lblSoldSeats.Click += lblSoldSeats_Click;
        // 
        // lblAvailableSeats
        // 
        lblAvailableSeats.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
        lblAvailableSeats.ForeColor = Color.Green;
        lblAvailableSeats.Location = new Point(186, 4);
        lblAvailableSeats.Name = "lblAvailableSeats";
        lblAvailableSeats.Size = new Size(177, 46);
        lblAvailableSeats.TabIndex = 1;
        lblAvailableSeats.Text = "Boş: 0";
        lblAvailableSeats.TextAlign = ContentAlignment.MiddleRight;
        // 
        // lblCapacity
        // 
        lblCapacity.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
        lblCapacity.ForeColor = Color.Black;
        lblCapacity.Location = new Point(3, 4);
        lblCapacity.Name = "lblCapacity";
        lblCapacity.Size = new Size(177, 46);
        lblCapacity.TabIndex = 2;
        lblCapacity.Text = "Kapasite: 0";
        lblCapacity.TextAlign = ContentAlignment.MiddleRight;
        lblCapacity.Click += lblCapacity_Click;
        // 
        // pnlLeft
        // 
        pnlLeft.BackColor = Color.FromArgb(245, 245, 245);
        pnlLeft.Controls.Add(seatMap);
        pnlLeft.Controls.Add(pnlLegend);
        pnlLeft.Controls.Add(pnlSeatStats);
        pnlLeft.Dock = DockStyle.Fill;
        pnlLeft.Location = new Point(0, 123);
        pnlLeft.Margin = new Padding(3, 4, 3, 4);
        pnlLeft.Name = "pnlLeft";
        pnlLeft.Padding = new Padding(18, 21, 18, 21);
        pnlLeft.Size = new Size(925, 877);
        pnlLeft.TabIndex = 0;
        // 
        // seatMap
        // 
        seatMap.BackColor = Color.White;
        seatMap.Dock = DockStyle.Fill;
        seatMap.Location = new Point(18, 21);
        seatMap.Margin = new Padding(3, 4, 3, 24);
        seatMap.Name = "seatMap";
        seatMap.Size = new Size(889, 713);
        seatMap.TabIndex = 0;
        seatMap.SeatClicked += seatMap_SeatClicked;
        // 
        // pnlLegend
        // 
        pnlLegend.BackColor = Color.White;
        pnlLegend.Dock = DockStyle.Bottom;
        pnlLegend.Location = new Point(18, 734);
        pnlLegend.Margin = new Padding(3, 4, 3, 4);
        pnlLegend.Name = "pnlLegend";
        pnlLegend.Size = new Size(889, 61);
        pnlLegend.TabIndex = 1;
        // 
        // pnlRight
        // 
        pnlRight.BackColor = Color.White;
        pnlRight.Controls.Add(btnPurchase);
        pnlRight.Controls.Add(btnClear);
        pnlRight.Controls.Add(txtEmail);
        pnlRight.Controls.Add(lblEmail);
        pnlRight.Controls.Add(txtFullName);
        pnlRight.Controls.Add(lblFullName);
        pnlRight.Controls.Add(lblCustomerTitle);
        pnlRight.Controls.Add(lblTotalPrice);
        pnlRight.Controls.Add(lblDiscount);
        pnlRight.Controls.Add(lblSubtotal);
        pnlRight.Controls.Add(lstSelectedSeats);
        pnlRight.Controls.Add(lblTicketCount);
        pnlRight.Controls.Add(lblRemainingTime);
        pnlRight.Controls.Add(lblCartTitle);
        pnlRight.Dock = DockStyle.Right;
        pnlRight.Location = new Point(925, 123);
        pnlRight.Margin = new Padding(3, 4, 3, 4);
        pnlRight.Name = "pnlRight";
        pnlRight.Padding = new Padding(21, 24, 21, 24);
        pnlRight.Size = new Size(389, 877);
        pnlRight.TabIndex = 1;
        // 
        // btnPurchase
        // 
        btnPurchase.BackColor = Color.FromArgb(0, 64, 0);
        btnPurchase.FlatAppearance.BorderSize = 0;
        btnPurchase.FlatStyle = FlatStyle.Flat;
        btnPurchase.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
        btnPurchase.ForeColor = Color.PaleGreen;
        btnPurchase.Location = new Point(201, 717);
        btnPurchase.Margin = new Padding(3, 4, 3, 4);
        btnPurchase.Name = "btnPurchase";
        btnPurchase.Size = new Size(165, 56);
        btnPurchase.TabIndex = 0;
        btnPurchase.Text = "Satın Al";
        btnPurchase.UseVisualStyleBackColor = false;
        btnPurchase.Click += btnPurchase_Click;
        // 
        // btnClear
        // 
        btnClear.BackColor = Color.FromArgb(226, 232, 240);
        btnClear.FlatAppearance.BorderSize = 0;
        btnClear.FlatStyle = FlatStyle.Flat;
        btnClear.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        btnClear.ForeColor = Color.FromArgb(38, 60, 88);
        btnClear.Location = new Point(21, 717);
        btnClear.Margin = new Padding(3, 4, 3, 4);
        btnClear.Name = "btnClear";
        btnClear.Size = new Size(165, 56);
        btnClear.TabIndex = 1;
        btnClear.Text = "Sepeti Temizle";
        btnClear.UseVisualStyleBackColor = false;
        btnClear.Click += btnClear_Click;
        // 
        // txtEmail
        // 
        txtEmail.Font = new Font("Segoe UI", 10F);
        txtEmail.Location = new Point(21, 656);
        txtEmail.Margin = new Padding(3, 4, 3, 4);
        txtEmail.Name = "txtEmail";
        txtEmail.Size = new Size(345, 30);
        txtEmail.TabIndex = 2;
        // 
        // lblEmail
        // 
        lblEmail.AutoSize = true;
        lblEmail.Font = new Font("Segoe UI", 10F);
        lblEmail.Location = new Point(21, 624);
        lblEmail.Name = "lblEmail";
        lblEmail.Size = new Size(68, 23);
        lblEmail.TabIndex = 3;
        lblEmail.Text = "E-posta";
        // 
        // txtFullName
        // 
        txtFullName.Font = new Font("Segoe UI", 10F);
        txtFullName.Location = new Point(21, 576);
        txtFullName.Margin = new Padding(3, 4, 3, 4);
        txtFullName.Name = "txtFullName";
        txtFullName.Size = new Size(345, 30);
        txtFullName.TabIndex = 4;
        // 
        // lblFullName
        // 
        lblFullName.AutoSize = true;
        lblFullName.Font = new Font("Segoe UI", 10F);
        lblFullName.Location = new Point(21, 544);
        lblFullName.Name = "lblFullName";
        lblFullName.Size = new Size(82, 23);
        lblFullName.TabIndex = 5;
        lblFullName.Text = "Ad Soyad";
        // 
        // lblCustomerTitle
        // 
        lblCustomerTitle.AutoSize = true;
        lblCustomerTitle.Font = new Font("Segoe UI", 11.5F, FontStyle.Bold);
        lblCustomerTitle.ForeColor = Color.FromArgb(38, 60, 88);
        lblCustomerTitle.Location = new Point(21, 501);
        lblCustomerTitle.Name = "lblCustomerTitle";
        lblCustomerTitle.Size = new Size(165, 28);
        lblCustomerTitle.TabIndex = 6;
        lblCustomerTitle.Text = "Müşteri Bilgileri";
        // 
        // lblTotalPrice
        // 
        lblTotalPrice.AutoSize = true;
        lblTotalPrice.Font = new Font("Segoe UI", 12.5F, FontStyle.Bold);
        lblTotalPrice.ForeColor = Color.FromArgb(38, 60, 88);
        lblTotalPrice.Location = new Point(21, 443);
        lblTotalPrice.Name = "lblTotalPrice";
        lblTotalPrice.Size = new Size(168, 30);
        lblTotalPrice.TabIndex = 7;
        lblTotalPrice.Text = "Toplam: 0,00 TL";
        // 
        // lblDiscount
        // 
        lblDiscount.AutoSize = true;
        lblDiscount.Font = new Font("Segoe UI", 10F);
        lblDiscount.ForeColor = Color.FromArgb(47, 133, 90);
        lblDiscount.Location = new Point(21, 403);
        lblDiscount.Name = "lblDiscount";
        lblDiscount.Size = new Size(276, 23);
        lblDiscount.TabIndex = 8;
        lblDiscount.Text = "Erken Rezervasyon İndirimi: 0,00 TL";
        // 
        // lblSubtotal
        // 
        lblSubtotal.AutoSize = true;
        lblSubtotal.Font = new Font("Segoe UI", 10F);
        lblSubtotal.Location = new Point(21, 368);
        lblSubtotal.Name = "lblSubtotal";
        lblSubtotal.Size = new Size(158, 23);
        lblSubtotal.TabIndex = 9;
        lblSubtotal.Text = "Ara Toplam: 0,00 TL";
        // 
        // lstSelectedSeats
        // 
        lstSelectedSeats.BorderStyle = BorderStyle.FixedSingle;
        lstSelectedSeats.Font = new Font("Segoe UI", 9.5F);
        lstSelectedSeats.Location = new Point(21, 136);
        lstSelectedSeats.Margin = new Padding(3, 4, 3, 4);
        lstSelectedSeats.Name = "lstSelectedSeats";
        lstSelectedSeats.Size = new Size(345, 212);
        lstSelectedSeats.TabIndex = 10;
        // 
        // lblTicketCount
        // 
        lblTicketCount.AutoSize = true;
        lblTicketCount.Font = new Font("Segoe UI", 10F);
        lblTicketCount.ForeColor = Color.FromArgb(60, 60, 60);
        lblTicketCount.Location = new Point(21, 101);
        lblTicketCount.Name = "lblTicketCount";
        lblTicketCount.Size = new Size(104, 23);
        lblTicketCount.TabIndex = 11;
        lblTicketCount.Text = "Seçili Bilet: 0";
        // 
        // lblRemainingTime
        // 
        lblRemainingTime.AutoSize = true;
        lblRemainingTime.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
        lblRemainingTime.ForeColor = Color.FromArgb(180, 60, 40);
        lblRemainingTime.Location = new Point(21, 64);
        lblRemainingTime.Name = "lblRemainingTime";
        lblRemainingTime.Size = new Size(146, 25);
        lblRemainingTime.TabIndex = 12;
        lblRemainingTime.Text = "Kalan Süre: --:--";
        // 
        // lblCartTitle
        // 
        lblCartTitle.AutoSize = true;
        lblCartTitle.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
        lblCartTitle.ForeColor = Color.FromArgb(38, 60, 88);
        lblCartTitle.Location = new Point(21, 21);
        lblCartTitle.Name = "lblCartTitle";
        lblCartTitle.Size = new Size(133, 30);
        lblCartTitle.TabIndex = 13;
        lblCartTitle.Text = "Sepet Özeti";
        // 
        // reservationTimer
        // 
        reservationTimer.Interval = 1000;
        reservationTimer.Tick += reservationTimer_Tick;
        // 
        // BookingForm
        // 
        AutoScaleDimensions = new SizeF(8F, 20F);
        AutoScaleMode = AutoScaleMode.Font;
        BackColor = Color.FromArgb(245, 245, 245);
        ClientSize = new Size(1314, 1000);
        Controls.Add(pnlLeft);
        Controls.Add(pnlRight);
        Controls.Add(pnlHeader);
        Margin = new Padding(3, 4, 3, 4);
        MinimumSize = new Size(1140, 891);
        Name = "BookingForm";
        StartPosition = FormStartPosition.CenterScreen;
        WindowState = FormWindowState.Maximized;
        FormClosing += BookingForm_FormClosing;
        Load += BookingForm_Load;
        pnlHeader.ResumeLayout(false);
        pnlHeader.PerformLayout();
        pnlSeatStats.ResumeLayout(false);
        pnlLeft.ResumeLayout(false);
        pnlRight.ResumeLayout(false);
        pnlRight.PerformLayout();
        ResumeLayout(false);
    }
}
