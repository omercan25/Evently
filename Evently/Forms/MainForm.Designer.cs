namespace Evently.Forms;

partial class MainForm
{
    private System.ComponentModel.IContainer? components = null;

    private Panel pnlHeader = null!;
    private Label lblTitle = null!;
    private Label lblCategory = null!;
    private ComboBox cmbCategory = null!;
    private Label lblTicketSearch = null!;
    private TextBox txtTicketSearch = null!;
    private Panel pnlContent = null!;
    private TabControl tabMain = null!;
    private TabPage tabEvents = null!;
    private TabPage tabSoldTickets = null!;
    private FlowLayoutPanel flpEvents = null!;
    private DataGridView dgvSoldTickets = null!;
    private Panel pnlFooter = null!;
    private Button btnSelectEvent = null!;
    private Button btnCancelTicket = null!;
    private Panel cardHamlet = null!;
    private PictureBox picHamlet = null!;
    private Label lblHamletName = null!;
    private Label lblHamletMeta = null!;
    private Label lblHamletVenue = null!;
    private Label lblHamletPrice = null!;
    private Panel cardCaz = null!;
    private PictureBox picCaz = null!;
    private Label lblCazName = null!;
    private Label lblCazMeta = null!;
    private Label lblCazVenue = null!;
    private Label lblCazPrice = null!;
    private Panel cardTolgshow = null!;
    private PictureBox picTolgshow = null!;
    private Label lblTolgshowName = null!;
    private Label lblTolgshowMeta = null!;
    private Label lblTolgshowVenue = null!;
    private Label lblTolgshowPrice = null!;
    private Panel cardTech27 = null!;
    private PictureBox picTech27 = null!;
    private Label lblTech27Name = null!;
    private Label lblTech27Meta = null!;
    private Label lblTech27Venue = null!;
    private Label lblTech27Price = null!;
    private Panel cardRammstein = null!;
    private PictureBox picRammstein = null!;
    private Label lblRammsteinName = null!;
    private Label lblRammsteinMeta = null!;
    private Label lblRammsteinVenue = null!;
    private Label lblRammsteinPrice = null!;
    private Panel cardAleksandrov = null!;
    private PictureBox picAleksandrov = null!;
    private Label lblAleksandrovName = null!;
    private Label lblAleksandrovMeta = null!;
    private Label lblAleksandrovVenue = null!;
    private Label lblAleksandrovPrice = null!;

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
        System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MainForm));
        pnlHeader = new Panel();
        txtTicketSearch = new TextBox();
        lblTicketSearch = new Label();
        cmbCategory = new ComboBox();
        lblCategory = new Label();
        lblTitle = new Label();
        pnlContent = new Panel();
        tabMain = new TabControl();
        tabEvents = new TabPage();
        flpEvents = new FlowLayoutPanel();
        cardHamlet = new Panel();
        picHamlet = new PictureBox();
        lblHamletName = new Label();
        lblHamletMeta = new Label();
        lblHamletVenue = new Label();
        lblHamletPrice = new Label();
        cardCaz = new Panel();
        picCaz = new PictureBox();
        lblCazName = new Label();
        lblCazMeta = new Label();
        lblCazVenue = new Label();
        lblCazPrice = new Label();
        cardTolgshow = new Panel();
        picTolgshow = new PictureBox();
        lblTolgshowName = new Label();
        lblTolgshowMeta = new Label();
        lblTolgshowVenue = new Label();
        lblTolgshowPrice = new Label();
        cardTech27 = new Panel();
        picTech27 = new PictureBox();
        lblTech27Name = new Label();
        lblTech27Meta = new Label();
        lblTech27Venue = new Label();
        lblTech27Price = new Label();
        cardRammstein = new Panel();
        picRammstein = new PictureBox();
        lblRammsteinName = new Label();
        lblRammsteinMeta = new Label();
        lblRammsteinVenue = new Label();
        lblRammsteinPrice = new Label();
        cardAleksandrov = new Panel();
        picAleksandrov = new PictureBox();
        lblAleksandrovName = new Label();
        lblAleksandrovMeta = new Label();
        lblAleksandrovVenue = new Label();
        lblAleksandrovPrice = new Label();
        tabSoldTickets = new TabPage();
        dgvSoldTickets = new DataGridView();
        pnlFooter = new Panel();
        btnCancelTicket = new Button();
        btnSelectEvent = new Button();
        pnlHeader.SuspendLayout();
        pnlContent.SuspendLayout();
        tabMain.SuspendLayout();
        tabEvents.SuspendLayout();
        flpEvents.SuspendLayout();
        cardHamlet.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)picHamlet).BeginInit();
        cardCaz.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)picCaz).BeginInit();
        cardTolgshow.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)picTolgshow).BeginInit();
        cardTech27.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)picTech27).BeginInit();
        cardRammstein.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)picRammstein).BeginInit();
        cardAleksandrov.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)picAleksandrov).BeginInit();
        tabSoldTickets.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)dgvSoldTickets).BeginInit();
        pnlFooter.SuspendLayout();
        SuspendLayout();
        // 
        // pnlHeader
        // 
        pnlHeader.BackColor = Color.FromArgb(255, 128, 0);
        pnlHeader.Controls.Add(txtTicketSearch);
        pnlHeader.Controls.Add(lblTicketSearch);
        pnlHeader.Controls.Add(cmbCategory);
        pnlHeader.Controls.Add(lblCategory);
        pnlHeader.Controls.Add(lblTitle);
        pnlHeader.Dock = DockStyle.Top;
        pnlHeader.Location = new Point(0, 0);
        pnlHeader.Margin = new Padding(3, 4, 3, 4);
        pnlHeader.Name = "pnlHeader";
        pnlHeader.Padding = new Padding(23, 19, 23, 19);
        pnlHeader.Size = new Size(1087, 101);
        pnlHeader.TabIndex = 2;
        // 
        // txtTicketSearch
        // 
        txtTicketSearch.Font = new Font("Segoe UI", 10F);
        txtTicketSearch.Location = new Point(760, 31);
        txtTicketSearch.Margin = new Padding(3, 4, 3, 4);
        txtTicketSearch.Name = "txtTicketSearch";
        txtTicketSearch.PlaceholderText = "Bilet no, müşteri, etkinlik veya koltuk...";
        txtTicketSearch.Size = new Size(299, 30);
        txtTicketSearch.TabIndex = 0;
        txtTicketSearch.Visible = false;
        txtTicketSearch.TextChanged += txtTicketSearch_TextChanged;
        // 
        // lblTicketSearch
        // 
        lblTicketSearch.Font = new Font("Segoe UI", 10F);
        lblTicketSearch.ForeColor = Color.White;
        lblTicketSearch.Location = new Point(663, 31);
        lblTicketSearch.Name = "lblTicketSearch";
        lblTicketSearch.Size = new Size(97, 36);
        lblTicketSearch.TabIndex = 1;
        lblTicketSearch.Text = "Bilet Ara:";
        lblTicketSearch.TextAlign = ContentAlignment.MiddleLeft;
        lblTicketSearch.Visible = false;
        // 
        // cmbCategory
        // 
        cmbCategory.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        cmbCategory.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbCategory.Font = new Font("Segoe UI", 10F);
        cmbCategory.Location = new Point(1660, 31);
        cmbCategory.Margin = new Padding(3, 4, 3, 4);
        cmbCategory.Name = "cmbCategory";
        cmbCategory.Size = new Size(257, 31);
        cmbCategory.TabIndex = 2;
        cmbCategory.SelectedIndexChanged += cmbCategory_SelectedIndexChanged;
        // 
        // lblCategory
        // 
        lblCategory.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        lblCategory.AutoSize = true;
        lblCategory.Font = new Font("Segoe UI", 10F);
        lblCategory.ForeColor = Color.White;
        lblCategory.Location = new Point(1612, 35);
        lblCategory.Name = "lblCategory";
        lblCategory.Size = new Size(39, 23);
        lblCategory.TabIndex = 3;
        lblCategory.Text = "Tür:";
        // 
        // lblTitle
        // 
        lblTitle.AutoSize = true;
        lblTitle.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
        lblTitle.ForeColor = Color.White;
        lblTitle.Location = new Point(23, 27);
        lblTitle.Name = "lblTitle";
        lblTitle.Size = new Size(121, 41);
        lblTitle.TabIndex = 4;
        lblTitle.Text = "Evently";
        // 
        // pnlContent
        // 
        pnlContent.BackColor = Color.White;
        pnlContent.Controls.Add(tabMain);
        pnlContent.Dock = DockStyle.Fill;
        pnlContent.Location = new Point(0, 101);
        pnlContent.Margin = new Padding(3, 4, 3, 4);
        pnlContent.Name = "pnlContent";
        pnlContent.Padding = new Padding(23, 27, 23, 27);
        pnlContent.Size = new Size(1087, 633);
        pnlContent.TabIndex = 0;
        // 
        // tabMain
        // 
        tabMain.Controls.Add(tabEvents);
        tabMain.Controls.Add(tabSoldTickets);
        tabMain.Dock = DockStyle.Fill;
        tabMain.Font = new Font("Segoe UI", 10F);
        tabMain.Location = new Point(23, 27);
        tabMain.Margin = new Padding(3, 4, 3, 4);
        tabMain.Name = "tabMain";
        tabMain.SelectedIndex = 0;
        tabMain.Size = new Size(1041, 579);
        tabMain.TabIndex = 0;
        tabMain.SelectedIndexChanged += tabMain_SelectedIndexChanged;
        // 
        // tabEvents
        // 
        tabEvents.BackColor = Color.FromArgb(245, 245, 245);
        tabEvents.Controls.Add(flpEvents);
        tabEvents.Location = new Point(4, 32);
        tabEvents.Margin = new Padding(3, 4, 3, 4);
        tabEvents.Name = "tabEvents";
        tabEvents.Padding = new Padding(9, 11, 9, 11);
        tabEvents.Size = new Size(1033, 543);
        tabEvents.TabIndex = 0;
        tabEvents.Text = "Etkinlikler";
        // 
        // flpEvents
        // 
        flpEvents.AutoScroll = true;
        flpEvents.BackColor = Color.FromArgb(245, 245, 245);
        flpEvents.Controls.Add(cardHamlet);
        flpEvents.Controls.Add(cardCaz);
        flpEvents.Controls.Add(cardTolgshow);
        flpEvents.Controls.Add(cardTech27);
        flpEvents.Controls.Add(cardRammstein);
        flpEvents.Controls.Add(cardAleksandrov);
        flpEvents.Dock = DockStyle.Fill;
        flpEvents.Location = new Point(9, 11);
        flpEvents.Margin = new Padding(3, 4, 3, 4);
        flpEvents.Name = "flpEvents";
        flpEvents.Padding = new Padding(7, 8, 7, 8);
        flpEvents.Size = new Size(1015, 521);
        flpEvents.TabIndex = 0;
        flpEvents.Paint += flpEvents_Paint;
        // 
        // cardHamlet
        // 
        cardHamlet.BackColor = Color.White;
        cardHamlet.BorderStyle = BorderStyle.FixedSingle;
        cardHamlet.Controls.Add(picHamlet);
        cardHamlet.Controls.Add(lblHamletName);
        cardHamlet.Controls.Add(lblHamletMeta);
        cardHamlet.Controls.Add(lblHamletVenue);
        cardHamlet.Controls.Add(lblHamletPrice);
        cardHamlet.Cursor = Cursors.Hand;
        cardHamlet.Location = new Point(16, 19);
        cardHamlet.Margin = new Padding(9, 11, 9, 11);
        cardHamlet.Name = "cardHamlet";
        cardHamlet.Size = new Size(308, 343);
        cardHamlet.TabIndex = 0;
        // 
        // picHamlet
        // 
        picHamlet.BackColor = Color.FromArgb(240, 242, 245);
        picHamlet.Image = (Image)resources.GetObject("picHamlet.Image");
        picHamlet.Location = new Point(9, 11);
        picHamlet.Margin = new Padding(3, 4, 3, 4);
        picHamlet.Name = "picHamlet";
        picHamlet.Size = new Size(288, 189);
        picHamlet.SizeMode = PictureBoxSizeMode.Zoom;
        picHamlet.TabIndex = 0;
        picHamlet.TabStop = false;
        // 
        // lblHamletName
        // 
        lblHamletName.AutoEllipsis = true;
        lblHamletName.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
        lblHamletName.ForeColor = Color.FromArgb(38, 60, 88);
        lblHamletName.Location = new Point(9, 208);
        lblHamletName.Name = "lblHamletName";
        lblHamletName.Size = new Size(288, 32);
        lblHamletName.TabIndex = 1;
        lblHamletName.Text = "Hamlet";
        // 
        // lblHamletMeta
        // 
        lblHamletMeta.AutoEllipsis = true;
        lblHamletMeta.Font = new Font("Segoe UI", 9F);
        lblHamletMeta.ForeColor = Color.FromArgb(90, 90, 90);
        lblHamletMeta.Location = new Point(9, 243);
        lblHamletMeta.Name = "lblHamletMeta";
        lblHamletMeta.Size = new Size(288, 27);
        lblHamletMeta.TabIndex = 2;
        lblHamletMeta.Text = "Tiyatro  |  28.12.2026 19:30";
        // 
        // lblHamletVenue
        // 
        lblHamletVenue.AutoEllipsis = true;
        lblHamletVenue.Font = new Font("Segoe UI", 9F);
        lblHamletVenue.ForeColor = Color.FromArgb(90, 90, 90);
        lblHamletVenue.Location = new Point(9, 269);
        lblHamletVenue.Name = "lblHamletVenue";
        lblHamletVenue.Size = new Size(288, 27);
        lblHamletVenue.TabIndex = 3;
        lblHamletVenue.Text = "Zorlu PSM";
        // 
        // lblHamletPrice
        // 
        lblHamletPrice.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        lblHamletPrice.ForeColor = Color.FromArgb(47, 133, 90);
        lblHamletPrice.Location = new Point(9, 301);
        lblHamletPrice.Name = "lblHamletPrice";
        lblHamletPrice.Size = new Size(288, 29);
        lblHamletPrice.TabIndex = 4;
        lblHamletPrice.Text = "Başlangıç: 300,00 TL";
        // 
        // cardCaz
        // 
        cardCaz.BackColor = Color.White;
        cardCaz.BorderStyle = BorderStyle.FixedSingle;
        cardCaz.Controls.Add(picCaz);
        cardCaz.Controls.Add(lblCazName);
        cardCaz.Controls.Add(lblCazMeta);
        cardCaz.Controls.Add(lblCazVenue);
        cardCaz.Controls.Add(lblCazPrice);
        cardCaz.Cursor = Cursors.Hand;
        cardCaz.Location = new Point(342, 19);
        cardCaz.Margin = new Padding(9, 11, 9, 11);
        cardCaz.Name = "cardCaz";
        cardCaz.Size = new Size(308, 343);
        cardCaz.TabIndex = 1;
        // 
        // picCaz
        // 
        picCaz.BackColor = Color.FromArgb(240, 242, 245);
        picCaz.Image = (Image)resources.GetObject("picCaz.Image");
        picCaz.Location = new Point(9, 11);
        picCaz.Margin = new Padding(3, 4, 3, 4);
        picCaz.Name = "picCaz";
        picCaz.Size = new Size(288, 189);
        picCaz.SizeMode = PictureBoxSizeMode.Zoom;
        picCaz.TabIndex = 0;
        picCaz.TabStop = false;
        // 
        // lblCazName
        // 
        lblCazName.AutoEllipsis = true;
        lblCazName.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
        lblCazName.ForeColor = Color.FromArgb(38, 60, 88);
        lblCazName.Location = new Point(9, 208);
        lblCazName.Name = "lblCazName";
        lblCazName.Size = new Size(288, 32);
        lblCazName.TabIndex = 1;
        lblCazName.Text = "Caz Gecesi";
        // 
        // lblCazMeta
        // 
        lblCazMeta.AutoEllipsis = true;
        lblCazMeta.Font = new Font("Segoe UI", 9F);
        lblCazMeta.ForeColor = Color.FromArgb(90, 90, 90);
        lblCazMeta.Location = new Point(9, 243);
        lblCazMeta.Name = "lblCazMeta";
        lblCazMeta.Size = new Size(288, 27);
        lblCazMeta.TabIndex = 2;
        lblCazMeta.Text = "Konser  |  31.12.2026 22:00";
        // 
        // lblCazVenue
        // 
        lblCazVenue.AutoEllipsis = true;
        lblCazVenue.Font = new Font("Segoe UI", 9F);
        lblCazVenue.ForeColor = Color.FromArgb(90, 90, 90);
        lblCazVenue.Location = new Point(9, 269);
        lblCazVenue.Name = "lblCazVenue";
        lblCazVenue.Size = new Size(288, 27);
        lblCazVenue.TabIndex = 3;
        lblCazVenue.Text = "CRR Konser Salonu";
        // 
        // lblCazPrice
        // 
        lblCazPrice.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        lblCazPrice.ForeColor = Color.FromArgb(47, 133, 90);
        lblCazPrice.Location = new Point(9, 301);
        lblCazPrice.Name = "lblCazPrice";
        lblCazPrice.Size = new Size(288, 29);
        lblCazPrice.TabIndex = 4;
        lblCazPrice.Text = "Başlangıç: 400,00 TL";
        // 
        // cardTolgshow
        // 
        cardTolgshow.BackColor = Color.White;
        cardTolgshow.BorderStyle = BorderStyle.FixedSingle;
        cardTolgshow.Controls.Add(picTolgshow);
        cardTolgshow.Controls.Add(lblTolgshowName);
        cardTolgshow.Controls.Add(lblTolgshowMeta);
        cardTolgshow.Controls.Add(lblTolgshowVenue);
        cardTolgshow.Controls.Add(lblTolgshowPrice);
        cardTolgshow.Cursor = Cursors.Hand;
        cardTolgshow.Location = new Point(668, 19);
        cardTolgshow.Margin = new Padding(9, 11, 9, 11);
        cardTolgshow.Name = "cardTolgshow";
        cardTolgshow.Size = new Size(308, 343);
        cardTolgshow.TabIndex = 2;
        // 
        // picTolgshow
        // 
        picTolgshow.BackColor = Color.FromArgb(240, 242, 245);
        picTolgshow.Image = (Image)resources.GetObject("picTolgshow.Image");
        picTolgshow.Location = new Point(9, 11);
        picTolgshow.Margin = new Padding(3, 4, 3, 4);
        picTolgshow.Name = "picTolgshow";
        picTolgshow.Size = new Size(288, 189);
        picTolgshow.SizeMode = PictureBoxSizeMode.Zoom;
        picTolgshow.TabIndex = 0;
        picTolgshow.TabStop = false;
        // 
        // lblTolgshowName
        // 
        lblTolgshowName.AutoEllipsis = true;
        lblTolgshowName.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
        lblTolgshowName.ForeColor = Color.FromArgb(38, 60, 88);
        lblTolgshowName.Location = new Point(9, 208);
        lblTolgshowName.Name = "lblTolgshowName";
        lblTolgshowName.Size = new Size(288, 32);
        lblTolgshowName.TabIndex = 1;
        lblTolgshowName.Text = "Tolgshow";
        // 
        // lblTolgshowMeta
        // 
        lblTolgshowMeta.AutoEllipsis = true;
        lblTolgshowMeta.Font = new Font("Segoe UI", 9F);
        lblTolgshowMeta.ForeColor = Color.FromArgb(90, 90, 90);
        lblTolgshowMeta.Location = new Point(9, 243);
        lblTolgshowMeta.Name = "lblTolgshowMeta";
        lblTolgshowMeta.Size = new Size(288, 27);
        lblTolgshowMeta.TabIndex = 2;
        lblTolgshowMeta.Text = "Stand-Up  |  08.01.2027 20:30";
        // 
        // lblTolgshowVenue
        // 
        lblTolgshowVenue.AutoEllipsis = true;
        lblTolgshowVenue.Font = new Font("Segoe UI", 9F);
        lblTolgshowVenue.ForeColor = Color.FromArgb(90, 90, 90);
        lblTolgshowVenue.Location = new Point(9, 269);
        lblTolgshowVenue.Name = "lblTolgshowVenue";
        lblTolgshowVenue.Size = new Size(288, 27);
        lblTolgshowVenue.TabIndex = 3;
        lblTolgshowVenue.Text = "BKM Mutfak";
        // 
        // lblTolgshowPrice
        // 
        lblTolgshowPrice.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        lblTolgshowPrice.ForeColor = Color.FromArgb(47, 133, 90);
        lblTolgshowPrice.Location = new Point(9, 301);
        lblTolgshowPrice.Name = "lblTolgshowPrice";
        lblTolgshowPrice.Size = new Size(288, 29);
        lblTolgshowPrice.TabIndex = 4;
        lblTolgshowPrice.Text = "Başlangıç: 320,00 TL";
        // 
        // cardTech27
        // 
        cardTech27.BackColor = Color.White;
        cardTech27.BorderStyle = BorderStyle.FixedSingle;
        cardTech27.Controls.Add(picTech27);
        cardTech27.Controls.Add(lblTech27Name);
        cardTech27.Controls.Add(lblTech27Meta);
        cardTech27.Controls.Add(lblTech27Venue);
        cardTech27.Controls.Add(lblTech27Price);
        cardTech27.Cursor = Cursors.Hand;
        cardTech27.Location = new Point(16, 384);
        cardTech27.Margin = new Padding(9, 11, 9, 11);
        cardTech27.Name = "cardTech27";
        cardTech27.Size = new Size(308, 343);
        cardTech27.TabIndex = 3;
        // 
        // picTech27
        // 
        picTech27.BackColor = Color.FromArgb(240, 242, 245);
        picTech27.Image = (Image)resources.GetObject("picTech27.Image");
        picTech27.Location = new Point(9, 11);
        picTech27.Margin = new Padding(3, 4, 3, 4);
        picTech27.Name = "picTech27";
        picTech27.Size = new Size(288, 189);
        picTech27.SizeMode = PictureBoxSizeMode.Zoom;
        picTech27.TabIndex = 0;
        picTech27.TabStop = false;
        // 
        // lblTech27Name
        // 
        lblTech27Name.AutoEllipsis = true;
        lblTech27Name.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
        lblTech27Name.ForeColor = Color.FromArgb(38, 60, 88);
        lblTech27Name.Location = new Point(9, 208);
        lblTech27Name.Name = "lblTech27Name";
        lblTech27Name.Size = new Size(288, 32);
        lblTech27Name.TabIndex = 1;
        lblTech27Name.Text = "Tech'27 : AI Age";
        // 
        // lblTech27Meta
        // 
        lblTech27Meta.AutoEllipsis = true;
        lblTech27Meta.Font = new Font("Segoe UI", 9F);
        lblTech27Meta.ForeColor = Color.FromArgb(90, 90, 90);
        lblTech27Meta.Location = new Point(9, 243);
        lblTech27Meta.Name = "lblTech27Meta";
        lblTech27Meta.Size = new Size(288, 27);
        lblTech27Meta.TabIndex = 2;
        lblTech27Meta.Text = "Konferans  |  10.01.2027 10:00";
        // 
        // lblTech27Venue
        // 
        lblTech27Venue.AutoEllipsis = true;
        lblTech27Venue.Font = new Font("Segoe UI", 9F);
        lblTech27Venue.ForeColor = Color.FromArgb(90, 90, 90);
        lblTech27Venue.Location = new Point(9, 269);
        lblTech27Venue.Name = "lblTech27Venue";
        lblTech27Venue.Size = new Size(288, 27);
        lblTech27Venue.TabIndex = 3;
        lblTech27Venue.Text = "Lütfi Kırdar Kongre Merkezi";
        // 
        // lblTech27Price
        // 
        lblTech27Price.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        lblTech27Price.ForeColor = Color.FromArgb(47, 133, 90);
        lblTech27Price.Location = new Point(9, 301);
        lblTech27Price.Name = "lblTech27Price";
        lblTech27Price.Size = new Size(288, 29);
        lblTech27Price.TabIndex = 4;
        lblTech27Price.Text = "Başlangıç: 250,00 TL";
        // 
        // cardRammstein
        // 
        cardRammstein.BackColor = Color.White;
        cardRammstein.BorderStyle = BorderStyle.FixedSingle;
        cardRammstein.Controls.Add(picRammstein);
        cardRammstein.Controls.Add(lblRammsteinName);
        cardRammstein.Controls.Add(lblRammsteinMeta);
        cardRammstein.Controls.Add(lblRammsteinVenue);
        cardRammstein.Controls.Add(lblRammsteinPrice);
        cardRammstein.Cursor = Cursors.Hand;
        cardRammstein.Location = new Point(342, 384);
        cardRammstein.Margin = new Padding(9, 11, 9, 11);
        cardRammstein.Name = "cardRammstein";
        cardRammstein.Size = new Size(308, 343);
        cardRammstein.TabIndex = 4;
        // 
        // picRammstein
        // 
        picRammstein.BackColor = Color.FromArgb(240, 242, 245);
        picRammstein.Image = (Image)resources.GetObject("picRammstein.Image");
        picRammstein.Location = new Point(9, 11);
        picRammstein.Margin = new Padding(3, 4, 3, 4);
        picRammstein.Name = "picRammstein";
        picRammstein.Size = new Size(288, 189);
        picRammstein.SizeMode = PictureBoxSizeMode.Zoom;
        picRammstein.TabIndex = 0;
        picRammstein.TabStop = false;
        // 
        // lblRammsteinName
        // 
        lblRammsteinName.AutoEllipsis = true;
        lblRammsteinName.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
        lblRammsteinName.ForeColor = Color.FromArgb(38, 60, 88);
        lblRammsteinName.Location = new Point(9, 208);
        lblRammsteinName.Name = "lblRammsteinName";
        lblRammsteinName.Size = new Size(288, 32);
        lblRammsteinName.TabIndex = 1;
        lblRammsteinName.Text = "Rammstein";
        // 
        // lblRammsteinMeta
        // 
        lblRammsteinMeta.AutoEllipsis = true;
        lblRammsteinMeta.Font = new Font("Segoe UI", 9F);
        lblRammsteinMeta.ForeColor = Color.FromArgb(90, 90, 90);
        lblRammsteinMeta.Location = new Point(9, 243);
        lblRammsteinMeta.Name = "lblRammsteinMeta";
        lblRammsteinMeta.Size = new Size(288, 27);
        lblRammsteinMeta.TabIndex = 2;
        lblRammsteinMeta.Text = "Konser  |  15.01.2027 21:00";
        // 
        // lblRammsteinVenue
        // 
        lblRammsteinVenue.AutoEllipsis = true;
        lblRammsteinVenue.Font = new Font("Segoe UI", 9F);
        lblRammsteinVenue.ForeColor = Color.FromArgb(90, 90, 90);
        lblRammsteinVenue.Location = new Point(9, 269);
        lblRammsteinVenue.Name = "lblRammsteinVenue";
        lblRammsteinVenue.Size = new Size(288, 27);
        lblRammsteinVenue.TabIndex = 3;
        lblRammsteinVenue.Text = "Bostancı Gösteri Merkezi";
        // 
        // lblRammsteinPrice
        // 
        lblRammsteinPrice.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        lblRammsteinPrice.ForeColor = Color.FromArgb(47, 133, 90);
        lblRammsteinPrice.Location = new Point(9, 301);
        lblRammsteinPrice.Name = "lblRammsteinPrice";
        lblRammsteinPrice.Size = new Size(288, 29);
        lblRammsteinPrice.TabIndex = 4;
        lblRammsteinPrice.Text = "Başlangıç: 500,00 TL";
        // 
        // cardAleksandrov
        // 
        cardAleksandrov.BackColor = Color.White;
        cardAleksandrov.BorderStyle = BorderStyle.FixedSingle;
        cardAleksandrov.Controls.Add(picAleksandrov);
        cardAleksandrov.Controls.Add(lblAleksandrovName);
        cardAleksandrov.Controls.Add(lblAleksandrovMeta);
        cardAleksandrov.Controls.Add(lblAleksandrovVenue);
        cardAleksandrov.Controls.Add(lblAleksandrovPrice);
        cardAleksandrov.Cursor = Cursors.Hand;
        cardAleksandrov.Location = new Point(668, 384);
        cardAleksandrov.Margin = new Padding(9, 11, 9, 11);
        cardAleksandrov.Name = "cardAleksandrov";
        cardAleksandrov.Size = new Size(308, 343);
        cardAleksandrov.TabIndex = 5;
        // 
        // picAleksandrov
        // 
        picAleksandrov.BackColor = Color.FromArgb(240, 242, 245);
        picAleksandrov.Image = (Image)resources.GetObject("picAleksandrov.Image");
        picAleksandrov.Location = new Point(9, 11);
        picAleksandrov.Margin = new Padding(3, 4, 3, 4);
        picAleksandrov.Name = "picAleksandrov";
        picAleksandrov.Size = new Size(288, 189);
        picAleksandrov.SizeMode = PictureBoxSizeMode.Zoom;
        picAleksandrov.TabIndex = 0;
        picAleksandrov.TabStop = false;
        // 
        // lblAleksandrovName
        // 
        lblAleksandrovName.AutoEllipsis = true;
        lblAleksandrovName.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
        lblAleksandrovName.ForeColor = Color.FromArgb(38, 60, 88);
        lblAleksandrovName.Location = new Point(9, 208);
        lblAleksandrovName.Name = "lblAleksandrovName";
        lblAleksandrovName.Size = new Size(288, 32);
        lblAleksandrovName.TabIndex = 1;
        lblAleksandrovName.Text = "Aleksandrov Rus Kızılordu Korosu";
        // 
        // lblAleksandrovMeta
        // 
        lblAleksandrovMeta.AutoEllipsis = true;
        lblAleksandrovMeta.Font = new Font("Segoe UI", 9F);
        lblAleksandrovMeta.ForeColor = Color.FromArgb(90, 90, 90);
        lblAleksandrovMeta.Location = new Point(9, 243);
        lblAleksandrovMeta.Name = "lblAleksandrovMeta";
        lblAleksandrovMeta.Size = new Size(288, 27);
        lblAleksandrovMeta.TabIndex = 2;
        lblAleksandrovMeta.Text = "Konser  |  20.01.2027 20:00";
        // 
        // lblAleksandrovVenue
        // 
        lblAleksandrovVenue.AutoEllipsis = true;
        lblAleksandrovVenue.Font = new Font("Segoe UI", 9F);
        lblAleksandrovVenue.ForeColor = Color.FromArgb(90, 90, 90);
        lblAleksandrovVenue.Location = new Point(9, 269);
        lblAleksandrovVenue.Name = "lblAleksandrovVenue";
        lblAleksandrovVenue.Size = new Size(288, 27);
        lblAleksandrovVenue.TabIndex = 3;
        lblAleksandrovVenue.Text = "AKM Opera Salonu";
        // 
        // lblAleksandrovPrice
        // 
        lblAleksandrovPrice.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        lblAleksandrovPrice.ForeColor = Color.FromArgb(47, 133, 90);
        lblAleksandrovPrice.Location = new Point(9, 301);
        lblAleksandrovPrice.Name = "lblAleksandrovPrice";
        lblAleksandrovPrice.Size = new Size(288, 29);
        lblAleksandrovPrice.TabIndex = 4;
        lblAleksandrovPrice.Text = "Başlangıç: 350,00 TL";
        // 
        // tabSoldTickets
        // 
        tabSoldTickets.BackColor = Color.White;
        tabSoldTickets.Controls.Add(dgvSoldTickets);
        tabSoldTickets.Location = new Point(4, 32);
        tabSoldTickets.Margin = new Padding(3, 4, 3, 4);
        tabSoldTickets.Name = "tabSoldTickets";
        tabSoldTickets.Padding = new Padding(7, 8, 7, 8);
        tabSoldTickets.Size = new Size(1047, 543);
        tabSoldTickets.TabIndex = 1;
        tabSoldTickets.Text = "Satılan Biletler";
        // 
        // dgvSoldTickets
        // 
        dgvSoldTickets.AllowUserToAddRows = false;
        dgvSoldTickets.AllowUserToDeleteRows = false;
        dgvSoldTickets.AllowUserToResizeRows = false;
        dgvSoldTickets.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        dgvSoldTickets.BackgroundColor = Color.White;
        dgvSoldTickets.ColumnHeadersHeight = 36;
        dgvSoldTickets.Dock = DockStyle.Fill;
        dgvSoldTickets.Font = new Font("Segoe UI", 10F);
        dgvSoldTickets.Location = new Point(7, 8);
        dgvSoldTickets.Margin = new Padding(3, 4, 3, 4);
        dgvSoldTickets.MultiSelect = false;
        dgvSoldTickets.Name = "dgvSoldTickets";
        dgvSoldTickets.ReadOnly = true;
        dgvSoldTickets.RowHeadersVisible = false;
        dgvSoldTickets.RowHeadersWidth = 51;
        dgvSoldTickets.RowTemplate.Height = 32;
        dgvSoldTickets.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        dgvSoldTickets.Size = new Size(1033, 527);
        dgvSoldTickets.TabIndex = 0;
        // 
        // pnlFooter
        // 
        pnlFooter.BackColor = Color.FromArgb(245, 245, 245);
        pnlFooter.Controls.Add(btnCancelTicket);
        pnlFooter.Controls.Add(btnSelectEvent);
        pnlFooter.Dock = DockStyle.Bottom;
        pnlFooter.Location = new Point(0, 734);
        pnlFooter.Margin = new Padding(3, 4, 3, 4);
        pnlFooter.Name = "pnlFooter";
        pnlFooter.Padding = new Padding(23, 16, 23, 16);
        pnlFooter.Size = new Size(1087, 85);
        pnlFooter.TabIndex = 1;
        // 
        // btnCancelTicket
        // 
        btnCancelTicket.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        btnCancelTicket.BackColor = Color.FromArgb(180, 60, 40);
        btnCancelTicket.FlatAppearance.BorderSize = 0;
        btnCancelTicket.FlatStyle = FlatStyle.Flat;
        btnCancelTicket.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
        btnCancelTicket.ForeColor = Color.White;
        btnCancelTicket.Location = new Point(1738, 17);
        btnCancelTicket.Margin = new Padding(3, 4, 3, 4);
        btnCancelTicket.Name = "btnCancelTicket";
        btnCancelTicket.Size = new Size(181, 51);
        btnCancelTicket.TabIndex = 0;
        btnCancelTicket.Text = "Bileti İptal Et";
        btnCancelTicket.UseVisualStyleBackColor = false;
        btnCancelTicket.Visible = false;
        btnCancelTicket.Click += btnCancelTicket_Click;
        // 
        // btnSelectEvent
        // 
        btnSelectEvent.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        btnSelectEvent.BackColor = Color.FromArgb(38, 60, 88);
        btnSelectEvent.FlatAppearance.BorderSize = 0;
        btnSelectEvent.FlatStyle = FlatStyle.Flat;
        btnSelectEvent.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
        btnSelectEvent.ForeColor = Color.White;
        btnSelectEvent.Location = new Point(1738, 17);
        btnSelectEvent.Margin = new Padding(3, 4, 3, 4);
        btnSelectEvent.Name = "btnSelectEvent";
        btnSelectEvent.Size = new Size(181, 51);
        btnSelectEvent.TabIndex = 1;
        btnSelectEvent.Text = "Koltuk Seç";
        btnSelectEvent.UseVisualStyleBackColor = false;
        btnSelectEvent.Click += btnSelectEvent_Click;
        // 
        // MainForm
        // 
        AutoScaleDimensions = new SizeF(8F, 20F);
        AutoScaleMode = AutoScaleMode.Font;
        BackColor = Color.FromArgb(245, 245, 245);
        ClientSize = new Size(1087, 819);
        Controls.Add(pnlContent);
        Controls.Add(pnlFooter);
        Controls.Add(pnlHeader);
        Margin = new Padding(3, 4, 3, 4);
        MinimumSize = new Size(912, 624);
        Name = "MainForm";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Evently - Etkinlik ve Biletleme Sistemi";
        WindowState = FormWindowState.Maximized;
        Load += MainForm_Load;
        pnlHeader.ResumeLayout(false);
        pnlHeader.PerformLayout();
        pnlContent.ResumeLayout(false);
        tabMain.ResumeLayout(false);
        tabEvents.ResumeLayout(false);
        flpEvents.ResumeLayout(false);
        cardHamlet.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)picHamlet).EndInit();
        cardCaz.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)picCaz).EndInit();
        cardTolgshow.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)picTolgshow).EndInit();
        cardTech27.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)picTech27).EndInit();
        cardRammstein.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)picRammstein).EndInit();
        cardAleksandrov.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)picAleksandrov).EndInit();
        tabSoldTickets.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)dgvSoldTickets).EndInit();
        pnlFooter.ResumeLayout(false);
        ResumeLayout(false);
    }
}
