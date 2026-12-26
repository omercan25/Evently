using Evently.Modeller;
using Evently.Servisler;

namespace Evently.Formlar;

public partial class AnaForm : Form
{
    private readonly EtkinlikServisi _etkinlikServisi = new();
    private readonly RezervasyonServisi _rezervasyonServisi = new();
    private readonly (Panel Kart, int EtkinlikId, Label AdEtiketi, Label BilgiEtiketi, Label MekanEtiketi, Label FiyatEtiketi)[] _etkinlikKartlari;

    private Etkinlik? _seciliEtkinlik;
    private Panel? _seciliKart;

    public AnaForm()
    {
        InitializeComponent();

        _etkinlikKartlari =
        [
            (kartRammstein, 1, lblRammsteinAd, lblRammsteinBilgi, lblRammsteinMekan, lblRammsteinFiyat),
            (kartHamlet, 2, lblHamletAd, lblHamletBilgi, lblHamletMekan, lblHamletFiyat),
            (kartTech27, 3, lblTech27Ad, lblTech27Bilgi, lblTech27Mekan, lblTech27Fiyat),
            (kartCaz, 4, lblCazAd, lblCazBilgi, lblCazMekan, lblCazFiyat),
            (kartAleksandrov, 5, lblAleksandrovAd, lblAleksandrovBilgi, lblAleksandrovMekan, lblAleksandrovFiyat),
            (kartTolgshow, 6, lblTolgshowAd, lblTolgshowBilgi, lblTolgshowMekan, lblTolgshowFiyat)
        ];

        KartOlaylariniKaydet();
        SatilanBiletSutunlariniAyarla();
    }

    private void AnaForm_Yuklendi(object? gonderen, EventArgs e)
    {
        VeritabanindanVerileriYukle();
    }

    private void KartOlaylariniKaydet()
    {
        foreach (var oge in _etkinlikKartlari)
        {
            Panel kart = oge.Kart;

            void BuKartiSec(object? g, EventArgs e) => KartiSec(kart);
            void BuKartiAc(object? g, EventArgs e)
            {
                KartiSec(kart);
                SeciliEtkinligiAc();
            }

            kart.Click += BuKartiSec;
            kart.DoubleClick += BuKartiAc;

            foreach (Control altKontrol in kart.Controls)
            {
                altKontrol.Cursor = Cursors.Hand;
                altKontrol.Click += BuKartiSec;
                altKontrol.DoubleClick += BuKartiAc;
            }
        }
    }

    private void KartiSec(Panel kart)
    {
        if (_seciliKart != null)
        {
            _seciliKart.BackColor = Color.White;
        }

        _seciliKart = kart;
        _seciliEtkinlik = kart.Tag as Etkinlik;
        kart.BackColor = Color.FromArgb(228, 238, 248);
    }

    private void EtkinlikleriKartlaraBagla(List<Etkinlik> etkinlikler)
    {
        foreach (var oge in _etkinlikKartlari)
        {
            Etkinlik? etkinlik = etkinlikler.FirstOrDefault(e => e.EtkinlikId == oge.EtkinlikId);
            oge.Kart.Tag = etkinlik;

            if (etkinlik != null)
            {
                oge.AdEtiketi.Text = etkinlik.Ad;
                oge.BilgiEtiketi.Text = $"{etkinlik.Kategori}  |  {etkinlik.EtkinlikTarihi:dd.MM.yyyy HH:mm}";
                oge.MekanEtiketi.Text = etkinlik.Mekan;
                oge.FiyatEtiketi.Text = $"Başlangıç: {etkinlik.TemelFiyat:N2} TL";
            }
        }

        if (_seciliKart != null)
        {
            _seciliEtkinlik = _seciliKart.Tag as Etkinlik;
        }
    }

    private void SatilanBiletSutunlariniAyarla()
    {
        dgvSatilanBiletler.AutoGenerateColumns = false;

        dgvSatilanBiletler.Columns.Add(new DataGridViewTextBoxColumn
        {
            DataPropertyName = nameof(SatinAlinanBiletBilgisi.BiletId),
            HeaderText = "Bilet No",
            FillWeight = 8
        });
        dgvSatilanBiletler.Columns.Add(new DataGridViewTextBoxColumn
        {
            DataPropertyName = nameof(SatinAlinanBiletBilgisi.MusteriAdi),
            HeaderText = "Müşteri",
            FillWeight = 18
        });
        dgvSatilanBiletler.Columns.Add(new DataGridViewTextBoxColumn
        {
            DataPropertyName = nameof(SatinAlinanBiletBilgisi.MusteriEposta),
            HeaderText = "E-posta",
            FillWeight = 20
        });
        dgvSatilanBiletler.Columns.Add(new DataGridViewTextBoxColumn
        {
            DataPropertyName = nameof(SatinAlinanBiletBilgisi.EtkinlikAdi),
            HeaderText = "Etkinlik",
            FillWeight = 18
        });
        dgvSatilanBiletler.Columns.Add(new DataGridViewTextBoxColumn
        {
            DataPropertyName = nameof(SatinAlinanBiletBilgisi.KoltukNumarasi),
            HeaderText = "Koltuk",
            FillWeight = 9
        });
        dgvSatilanBiletler.Columns.Add(new DataGridViewTextBoxColumn
        {
            DataPropertyName = nameof(SatinAlinanBiletBilgisi.BiletTuru),
            HeaderText = "Tür",
            FillWeight = 8
        });
        dgvSatilanBiletler.Columns.Add(new DataGridViewTextBoxColumn
        {
            DataPropertyName = nameof(SatinAlinanBiletBilgisi.NihaiFiyat),
            HeaderText = "Ödenen Tutar",
            FillWeight = 11,
            DefaultCellStyle = new DataGridViewCellStyle { Format = "N2" }
        });
        dgvSatilanBiletler.Columns.Add(new DataGridViewTextBoxColumn
        {
            DataPropertyName = nameof(SatinAlinanBiletBilgisi.SatinAlmaTarihi),
            HeaderText = "Satın Alma Tarihi",
            FillWeight = 16,
            DefaultCellStyle = new DataGridViewCellStyle { Format = "dd.MM.yyyy HH:mm" }
        });
    }

    private void VeritabanindanVerileriYukle()
    {
        try
        {
            EtkinlikleriKartlaraBagla(_etkinlikServisi.EtkinlikleriGetir());
            dgvSatilanBiletler.DataSource = _rezervasyonServisi.SatilanBiletleriGetir();
        }
        catch (Exception hata)
        {
            MessageBox.Show(
                $"Veriler yüklenirken bir hata oluştu:\n{hata.Message}",
                "Veritabanı Hatası",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
        }
    }

    private void sekmeAna_SeciliSekmeDegisti(object? gonderen, EventArgs e)
    {
        bool satilanBiletlerSekmesiMi = sekmeAna.SelectedTab == sekmeSatilanBiletler;

        btnEtkinlikSec.Visible = !satilanBiletlerSekmesiMi;
        btnBiletIptal.Visible = satilanBiletlerSekmesiMi;
    }

    private void btnEtkinlikSec_Tiklandi(object? gonderen, EventArgs e)
    {
        SeciliEtkinligiAc();
    }

    private void btnBiletIptal_Tiklandi(object? gonderen, EventArgs e)
    {
        if (dgvSatilanBiletler.CurrentRow?.DataBoundItem is not SatinAlinanBiletBilgisi seciliBilet)
        {
            MessageBox.Show(
                "Lütfen iptal etmek istediğiniz bileti listeden seçiniz.",
                "Uyarı",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning);
            return;
        }

        DialogResult onay = MessageBox.Show(
            $"Aşağıdaki bileti iptal etmek istediğinizden emin misiniz?\n\n" +
            $"Bilet No: {seciliBilet.BiletId}\n" +
            $"Müşteri: {seciliBilet.MusteriAdi}\n" +
            $"Etkinlik: {seciliBilet.EtkinlikAdi}\n" +
            $"Koltuk: {seciliBilet.KoltukNumarasi} ({seciliBilet.BiletTuru})\n" +
            $"Tutar: {seciliBilet.NihaiFiyat:N2} TL\n\n" +
            $"Onayladığınızda bilet silinecek ve koltuk tekrar satışa açılacaktır.",
            "Bilet İptal Onayı",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Question);

        if (onay != DialogResult.Yes)
        {
            return;
        }

        try
        {
            _rezervasyonServisi.BiletIptalEt(seciliBilet.BiletId);
            VeritabanindanVerileriYukle();
            MessageBox.Show(
                "Bilet başarıyla iptal edildi. İlgili koltuk tekrar satılabilir duruma getirildi.",
                "İptal Tamamlandı",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }
        catch (Exception hata)
        {
            MessageBox.Show(
                hata.Message,
                "İptal Hatası",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning);
        }
    }

    private void SeciliEtkinligiAc()
    {
        if (_seciliEtkinlik == null)
        {
            MessageBox.Show(
                "Lütfen koltuk seçimi yapmak için listeden bir etkinlik seçiniz.",
                "Uyarı",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning);
            return;
        }

        if (!_seciliEtkinlik.GelecekteMi())
        {
            MessageBox.Show(
                "Geçmiş tarihli etkinlikler için bilet satın alma işlemi yapılamaz.",
                "Etkinlik Geçmiş",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning);
            return;
        }

        using var rezervasyonFormu = new RezervasyonFormu(_seciliEtkinlik);
        Hide();
        rezervasyonFormu.ShowDialog(this);
        Show();
        VeritabanindanVerileriYukle();
    }
}
