using Evently.Kontroller;

namespace Evently.Formlar;

partial class RezervasyonFormu
{
    private System.ComponentModel.IContainer components = null!;

    private Panel pnlUstBilgi = null!;
    private Panel pnlKoltukIstatistikleri = null!;
    private Button btnGeri = null!;
    private Label lblEtkinlikAdi = null!;
    private Label lblEtkinlikTarihi = null!;
    private Label lblMekan = null!;
    private Label lblKapasite = null!;
    private Label lblBosKoltuklar = null!;
    private Label lblSatilanKoltuklar = null!;

    private Panel pnlSol = null!;
    private KoltukHaritasiKontrolu koltukHaritasi = null!;
    private Panel pnlRenkAciklamasi = null!;

    private Panel pnlSag = null!;
    private Label lblSepetBaslik = null!;
    private Label lblKalanSure = null!;
    private Label lblBiletSayisi = null!;
    private ListBox lstSeciliKoltuklar = null!;
    private Label lblAraToplam = null!;
    private Label lblIndirim = null!;
    private Label lblToplamFiyat = null!;
    private Label lblMusteriBaslik = null!;
    private Label lblAdSoyad = null!;
    private TextBox txtAdSoyad = null!;
    private Label lblEposta = null!;
    private TextBox txtEposta = null!;
    private Button btnTemizle = null!;
    private Button btnSatinAl = null!;
    private System.Windows.Forms.Timer zamanlayiciRezervasyon = null!;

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
        pnlUstBilgi = new Panel();
        lblMekan = new Label();
        lblEtkinlikTarihi = new Label();
        lblEtkinlikAdi = new Label();
        btnGeri = new Button();
        pnlKoltukIstatistikleri = new Panel();
        lblSatilanKoltuklar = new Label();
        lblBosKoltuklar = new Label();
        lblKapasite = new Label();
        pnlSol = new Panel();
        koltukHaritasi = new KoltukHaritasiKontrolu();
        pnlRenkAciklamasi = new Panel();
        pnlSag = new Panel();
        btnSatinAl = new Button();
        btnTemizle = new Button();
        txtEposta = new TextBox();
        lblEposta = new Label();
        txtAdSoyad = new TextBox();
        lblAdSoyad = new Label();
        lblMusteriBaslik = new Label();
        lblToplamFiyat = new Label();
        lblIndirim = new Label();
        lblAraToplam = new Label();
        lstSeciliKoltuklar = new ListBox();
        lblBiletSayisi = new Label();
        lblKalanSure = new Label();
        lblSepetBaslik = new Label();
        zamanlayiciRezervasyon = new System.Windows.Forms.Timer(components);
        pnlUstBilgi.SuspendLayout();
        pnlKoltukIstatistikleri.SuspendLayout();
        pnlSol.SuspendLayout();
        pnlSag.SuspendLayout();
        SuspendLayout();
        // 
        // pnlUstBilgi
        // 
        pnlUstBilgi.BackColor = Color.FromArgb(255, 128, 0);
        pnlUstBilgi.Controls.Add(lblMekan);
        pnlUstBilgi.Controls.Add(lblEtkinlikTarihi);
        pnlUstBilgi.Controls.Add(lblEtkinlikAdi);
        pnlUstBilgi.Controls.Add(btnGeri);
        pnlUstBilgi.Dock = DockStyle.Top;
        pnlUstBilgi.Location = new Point(0, 0);
        pnlUstBilgi.Margin = new Padding(3, 4, 3, 4);
        pnlUstBilgi.Name = "pnlUstBilgi";
        pnlUstBilgi.Size = new Size(1314, 123);
        pnlUstBilgi.TabIndex = 2;
        // 
        // lblMekan
        // 
        lblMekan.AutoSize = true;
        lblMekan.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 162);
        lblMekan.ForeColor = Color.FromArgb(220, 230, 240);
        lblMekan.Location = new Point(389, 61);
        lblMekan.Name = "lblMekan";
        lblMekan.Size = new Size(126, 23);
        lblMekan.TabIndex = 3;
        lblMekan.Text = "Mekân / Salon";
        // 
        // lblEtkinlikTarihi
        // 
        lblEtkinlikTarihi.AutoSize = true;
        lblEtkinlikTarihi.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 162);
        lblEtkinlikTarihi.ForeColor = Color.FromArgb(220, 230, 240);
        lblEtkinlikTarihi.Location = new Point(146, 61);
        lblEtkinlikTarihi.Name = "lblEtkinlikTarihi";
        lblEtkinlikTarihi.Size = new Size(50, 23);
        lblEtkinlikTarihi.TabIndex = 4;
        lblEtkinlikTarihi.Text = "Tarih";
        // 
        // lblEtkinlikAdi
        // 
        lblEtkinlikAdi.AutoSize = true;
        lblEtkinlikAdi.Font = new Font("Segoe UI", 15F, FontStyle.Bold);
        lblEtkinlikAdi.ForeColor = Color.White;
        lblEtkinlikAdi.Location = new Point(144, 16);
        lblEtkinlikAdi.Name = "lblEtkinlikAdi";
        lblEtkinlikAdi.Size = new Size(149, 35);
        lblEtkinlikAdi.TabIndex = 5;
        lblEtkinlikAdi.Text = "Etkinlik Adı";
        // 
        // btnGeri
        // 
        btnGeri.BackColor = Color.FromArgb(255, 128, 0);
        btnGeri.FlatAppearance.BorderSize = 0;
        btnGeri.FlatStyle = FlatStyle.Flat;
        btnGeri.Font = new Font("Segoe UI", 32F, FontStyle.Bold);
        btnGeri.ForeColor = Color.White;
        btnGeri.Location = new Point(0, 0);
        btnGeri.Margin = new Padding(3, 4, 3, 4);
        btnGeri.Name = "btnGeri";
        btnGeri.Size = new Size(123, 123);
        btnGeri.TabIndex = 6;
        btnGeri.Text = "← ";
        btnGeri.UseVisualStyleBackColor = false;
        btnGeri.Click += btnGeri_Tiklandi;
        // 
        // pnlKoltukIstatistikleri
        // 
        pnlKoltukIstatistikleri.BackColor = Color.FromArgb(255, 128, 0);
        pnlKoltukIstatistikleri.Controls.Add(lblSatilanKoltuklar);
        pnlKoltukIstatistikleri.Controls.Add(lblBosKoltuklar);
        pnlKoltukIstatistikleri.Controls.Add(lblKapasite);
        pnlKoltukIstatistikleri.Dock = DockStyle.Bottom;
        pnlKoltukIstatistikleri.Location = new Point(18, 795);
        pnlKoltukIstatistikleri.Margin = new Padding(3, 4, 3, 4);
        pnlKoltukIstatistikleri.Name = "pnlKoltukIstatistikleri";
        pnlKoltukIstatistikleri.Size = new Size(889, 61);
        pnlKoltukIstatistikleri.TabIndex = 0;
        // 
        // lblSatilanKoltuklar
        // 
        lblSatilanKoltuklar.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
        lblSatilanKoltuklar.ForeColor = Color.Maroon;
        lblSatilanKoltuklar.Location = new Point(369, 4);
        lblSatilanKoltuklar.Name = "lblSatilanKoltuklar";
        lblSatilanKoltuklar.Size = new Size(177, 46);
        lblSatilanKoltuklar.TabIndex = 0;
        lblSatilanKoltuklar.Text = "Satılan: 0";
        lblSatilanKoltuklar.TextAlign = ContentAlignment.MiddleRight;
        // 
        // lblBosKoltuklar
        // 
        lblBosKoltuklar.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
        lblBosKoltuklar.ForeColor = Color.Green;
        lblBosKoltuklar.Location = new Point(186, 4);
        lblBosKoltuklar.Name = "lblBosKoltuklar";
        lblBosKoltuklar.Size = new Size(177, 46);
        lblBosKoltuklar.TabIndex = 1;
        lblBosKoltuklar.Text = "Boş: 0";
        lblBosKoltuklar.TextAlign = ContentAlignment.MiddleRight;
        // 
        // lblKapasite
        // 
        lblKapasite.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
        lblKapasite.ForeColor = Color.Black;
        lblKapasite.Location = new Point(3, 4);
        lblKapasite.Name = "lblKapasite";
        lblKapasite.Size = new Size(177, 46);
        lblKapasite.TabIndex = 2;
        lblKapasite.Text = "Kapasite: 0";
        lblKapasite.TextAlign = ContentAlignment.MiddleRight;
        // 
        // pnlSol
        // 
        pnlSol.BackColor = Color.FromArgb(245, 245, 245);
        pnlSol.Controls.Add(koltukHaritasi);
        pnlSol.Controls.Add(pnlRenkAciklamasi);
        pnlSol.Controls.Add(pnlKoltukIstatistikleri);
        pnlSol.Dock = DockStyle.Fill;
        pnlSol.Location = new Point(0, 123);
        pnlSol.Margin = new Padding(3, 4, 3, 4);
        pnlSol.Name = "pnlSol";
        pnlSol.Padding = new Padding(18, 21, 18, 21);
        pnlSol.Size = new Size(925, 877);
        pnlSol.TabIndex = 0;
        // 
        // koltukHaritasi
        // 
        koltukHaritasi.BackColor = Color.White;
        koltukHaritasi.Dock = DockStyle.Fill;
        koltukHaritasi.Location = new Point(18, 21);
        koltukHaritasi.Margin = new Padding(3, 4, 3, 24);
        koltukHaritasi.Name = "koltukHaritasi";
        koltukHaritasi.Size = new Size(889, 713);
        koltukHaritasi.TabIndex = 0;
        koltukHaritasi.KoltukTiklandi += koltukHaritasi_KoltukTiklandi;
        // 
        // pnlRenkAciklamasi
        // 
        pnlRenkAciklamasi.BackColor = Color.White;
        pnlRenkAciklamasi.Dock = DockStyle.Bottom;
        pnlRenkAciklamasi.Location = new Point(18, 734);
        pnlRenkAciklamasi.Margin = new Padding(3, 4, 3, 4);
        pnlRenkAciklamasi.Name = "pnlRenkAciklamasi";
        pnlRenkAciklamasi.Size = new Size(889, 61);
        pnlRenkAciklamasi.TabIndex = 1;
        // 
        // pnlSag
        // 
        pnlSag.BackColor = Color.White;
        pnlSag.Controls.Add(btnSatinAl);
        pnlSag.Controls.Add(btnTemizle);
        pnlSag.Controls.Add(txtEposta);
        pnlSag.Controls.Add(lblEposta);
        pnlSag.Controls.Add(txtAdSoyad);
        pnlSag.Controls.Add(lblAdSoyad);
        pnlSag.Controls.Add(lblMusteriBaslik);
        pnlSag.Controls.Add(lblToplamFiyat);
        pnlSag.Controls.Add(lblIndirim);
        pnlSag.Controls.Add(lblAraToplam);
        pnlSag.Controls.Add(lstSeciliKoltuklar);
        pnlSag.Controls.Add(lblBiletSayisi);
        pnlSag.Controls.Add(lblKalanSure);
        pnlSag.Controls.Add(lblSepetBaslik);
        pnlSag.Dock = DockStyle.Right;
        pnlSag.Location = new Point(925, 123);
        pnlSag.Margin = new Padding(3, 4, 3, 4);
        pnlSag.Name = "pnlSag";
        pnlSag.Padding = new Padding(21, 24, 21, 24);
        pnlSag.Size = new Size(389, 877);
        pnlSag.TabIndex = 1;
        // 
        // btnSatinAl
        // 
        btnSatinAl.BackColor = Color.FromArgb(0, 64, 0);
        btnSatinAl.FlatAppearance.BorderSize = 0;
        btnSatinAl.FlatStyle = FlatStyle.Flat;
        btnSatinAl.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
        btnSatinAl.ForeColor = Color.PaleGreen;
        btnSatinAl.Location = new Point(201, 717);
        btnSatinAl.Margin = new Padding(3, 4, 3, 4);
        btnSatinAl.Name = "btnSatinAl";
        btnSatinAl.Size = new Size(165, 56);
        btnSatinAl.TabIndex = 0;
        btnSatinAl.Text = "Satın Al";
        btnSatinAl.UseVisualStyleBackColor = false;
        btnSatinAl.Click += btnSatinAl_Tiklandi;
        // 
        // btnTemizle
        // 
        btnTemizle.BackColor = Color.FromArgb(226, 232, 240);
        btnTemizle.FlatAppearance.BorderSize = 0;
        btnTemizle.FlatStyle = FlatStyle.Flat;
        btnTemizle.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        btnTemizle.ForeColor = Color.FromArgb(38, 60, 88);
        btnTemizle.Location = new Point(21, 717);
        btnTemizle.Margin = new Padding(3, 4, 3, 4);
        btnTemizle.Name = "btnTemizle";
        btnTemizle.Size = new Size(165, 56);
        btnTemizle.TabIndex = 1;
        btnTemizle.Text = "Sepeti Temizle";
        btnTemizle.UseVisualStyleBackColor = false;
        btnTemizle.Click += btnTemizle_Tiklandi;
        // 
        // txtEposta
        // 
        txtEposta.Font = new Font("Segoe UI", 10F);
        txtEposta.Location = new Point(21, 656);
        txtEposta.Margin = new Padding(3, 4, 3, 4);
        txtEposta.Name = "txtEposta";
        txtEposta.Size = new Size(345, 30);
        txtEposta.TabIndex = 2;
        // 
        // lblEposta
        // 
        lblEposta.AutoSize = true;
        lblEposta.Font = new Font("Segoe UI", 10F);
        lblEposta.Location = new Point(21, 624);
        lblEposta.Name = "lblEposta";
        lblEposta.Size = new Size(68, 23);
        lblEposta.TabIndex = 3;
        lblEposta.Text = "E-posta";
        // 
        // txtAdSoyad
        // 
        txtAdSoyad.Font = new Font("Segoe UI", 10F);
        txtAdSoyad.Location = new Point(21, 576);
        txtAdSoyad.Margin = new Padding(3, 4, 3, 4);
        txtAdSoyad.Name = "txtAdSoyad";
        txtAdSoyad.Size = new Size(345, 30);
        txtAdSoyad.TabIndex = 4;
        // 
        // lblAdSoyad
        // 
        lblAdSoyad.AutoSize = true;
        lblAdSoyad.Font = new Font("Segoe UI", 10F);
        lblAdSoyad.Location = new Point(21, 544);
        lblAdSoyad.Name = "lblAdSoyad";
        lblAdSoyad.Size = new Size(82, 23);
        lblAdSoyad.TabIndex = 5;
        lblAdSoyad.Text = "Ad Soyad";
        // 
        // lblMusteriBaslik
        // 
        lblMusteriBaslik.AutoSize = true;
        lblMusteriBaslik.Font = new Font("Segoe UI", 11.5F, FontStyle.Bold);
        lblMusteriBaslik.ForeColor = Color.FromArgb(38, 60, 88);
        lblMusteriBaslik.Location = new Point(21, 501);
        lblMusteriBaslik.Name = "lblMusteriBaslik";
        lblMusteriBaslik.Size = new Size(165, 28);
        lblMusteriBaslik.TabIndex = 6;
        lblMusteriBaslik.Text = "Müşteri Bilgileri";
        // 
        // lblToplamFiyat
        // 
        lblToplamFiyat.AutoSize = true;
        lblToplamFiyat.Font = new Font("Segoe UI", 12.5F, FontStyle.Bold);
        lblToplamFiyat.ForeColor = Color.FromArgb(38, 60, 88);
        lblToplamFiyat.Location = new Point(21, 443);
        lblToplamFiyat.Name = "lblToplamFiyat";
        lblToplamFiyat.Size = new Size(168, 30);
        lblToplamFiyat.TabIndex = 7;
        lblToplamFiyat.Text = "Toplam: 0,00 TL";
        // 
        // lblIndirim
        // 
        lblIndirim.AutoSize = true;
        lblIndirim.Font = new Font("Segoe UI", 10F);
        lblIndirim.ForeColor = Color.FromArgb(47, 133, 90);
        lblIndirim.Location = new Point(21, 403);
        lblIndirim.Name = "lblIndirim";
        lblIndirim.Size = new Size(276, 23);
        lblIndirim.TabIndex = 8;
        lblIndirim.Text = "Erken Rezervasyon İndirimi: 0,00 TL";
        // 
        // lblAraToplam
        // 
        lblAraToplam.AutoSize = true;
        lblAraToplam.Font = new Font("Segoe UI", 10F);
        lblAraToplam.Location = new Point(21, 368);
        lblAraToplam.Name = "lblAraToplam";
        lblAraToplam.Size = new Size(158, 23);
        lblAraToplam.TabIndex = 9;
        lblAraToplam.Text = "Ara Toplam: 0,00 TL";
        // 
        // lstSeciliKoltuklar
        // 
        lstSeciliKoltuklar.BorderStyle = BorderStyle.FixedSingle;
        lstSeciliKoltuklar.Font = new Font("Segoe UI", 9.5F);
        lstSeciliKoltuklar.Location = new Point(21, 136);
        lstSeciliKoltuklar.Margin = new Padding(3, 4, 3, 4);
        lstSeciliKoltuklar.Name = "lstSeciliKoltuklar";
        lstSeciliKoltuklar.Size = new Size(345, 212);
        lstSeciliKoltuklar.TabIndex = 10;
        // 
        // lblBiletSayisi
        // 
        lblBiletSayisi.AutoSize = true;
        lblBiletSayisi.Font = new Font("Segoe UI", 10F);
        lblBiletSayisi.ForeColor = Color.FromArgb(60, 60, 60);
        lblBiletSayisi.Location = new Point(21, 101);
        lblBiletSayisi.Name = "lblBiletSayisi";
        lblBiletSayisi.Size = new Size(104, 23);
        lblBiletSayisi.TabIndex = 11;
        lblBiletSayisi.Text = "Seçili Bilet: 0";
        // 
        // lblKalanSure
        // 
        lblKalanSure.AutoSize = true;
        lblKalanSure.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
        lblKalanSure.ForeColor = Color.FromArgb(180, 60, 40);
        lblKalanSure.Location = new Point(21, 64);
        lblKalanSure.Name = "lblKalanSure";
        lblKalanSure.Size = new Size(146, 25);
        lblKalanSure.TabIndex = 12;
        lblKalanSure.Text = "Kalan Süre: --:--";
        // 
        // lblSepetBaslik
        // 
        lblSepetBaslik.AutoSize = true;
        lblSepetBaslik.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
        lblSepetBaslik.ForeColor = Color.FromArgb(38, 60, 88);
        lblSepetBaslik.Location = new Point(21, 21);
        lblSepetBaslik.Name = "lblSepetBaslik";
        lblSepetBaslik.Size = new Size(133, 30);
        lblSepetBaslik.TabIndex = 13;
        lblSepetBaslik.Text = "Sepet Özeti";
        // 
        // zamanlayiciRezervasyon
        // 
        zamanlayiciRezervasyon.Interval = 1000;
        zamanlayiciRezervasyon.Tick += zamanlayiciRezervasyon_Tik;
        // 
        // RezervasyonFormu
        // 
        AutoScaleDimensions = new SizeF(8F, 20F);
        AutoScaleMode = AutoScaleMode.Font;
        BackColor = Color.FromArgb(245, 245, 245);
        ClientSize = new Size(1314, 1000);
        Controls.Add(pnlSol);
        Controls.Add(pnlSag);
        Controls.Add(pnlUstBilgi);
        Margin = new Padding(3, 4, 3, 4);
        MinimumSize = new Size(1140, 891);
        Name = "RezervasyonFormu";
        StartPosition = FormStartPosition.CenterScreen;
        WindowState = FormWindowState.Maximized;
        FormClosing += RezervasyonFormu_Kapaniyor;
        Load += RezervasyonFormu_Yuklendi;
        pnlUstBilgi.ResumeLayout(false);
        pnlUstBilgi.PerformLayout();
        pnlKoltukIstatistikleri.ResumeLayout(false);
        pnlSol.ResumeLayout(false);
        pnlSag.ResumeLayout(false);
        pnlSag.PerformLayout();
        ResumeLayout(false);
    }
}
