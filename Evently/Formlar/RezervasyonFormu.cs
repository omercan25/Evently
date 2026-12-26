using Evently.Enumlar;
using Evently.Modeller;
using Evently.Servisler;
using Microsoft.Data.SqlClient;

namespace Evently.Formlar;

public partial class RezervasyonFormu : Form
{
    private readonly Etkinlik _etkinlik = null!;
    private readonly EtkinlikServisi _etkinlikServisi = new();
    private readonly RezervasyonServisi _rezervasyonServisi = new();
    private readonly Sepet _sepet = null!;
    private List<Koltuk> _koltuklar = new();

    public RezervasyonFormu()
    {
        InitializeComponent();
    }

    public RezervasyonFormu(Etkinlik etkinlik)
    {
        _etkinlik = etkinlik ?? throw new ArgumentNullException(nameof(etkinlik));
        _sepet = new Sepet(_etkinlik);
        InitializeComponent();
        RenkAciklamasiniOlustur();
    }

    private void RezervasyonFormu_Yuklendi(object? gonderen, EventArgs e)
    {
        lblEtkinlikAdi.Text = _etkinlik.Ad;
        lblEtkinlikTarihi.Text = $"Tarih: {_etkinlik.EtkinlikTarihi:dd.MM.yyyy HH:mm}";
        lblMekan.Text = $"Mekân: {_etkinlik.Mekan} ({_etkinlik.Salon})";

        KoltuklariYukleVeYenile();
    }

    private void RenkAciklamasiniOlustur()
    {
        pnlRenkAciklamasi.Controls.Clear();
        var ogeler = new (string Etiket, Color Renk)[]
        {
            ("Boş VIP", Color.FromArgb(242, 183, 5)),
            ("Boş Normal", Color.FromArgb(43, 108, 176)),
            ("Seçilen", Color.FromArgb(47, 133, 90)),
            ("Satılmış", Color.FromArgb(160, 174, 192))
        };

        int konumX = 18;
        foreach (var (metin, renk) in ogeler)
        {
            var kutu = new Panel
            {
                BackColor = renk,
                Size = new Size(18, 18),
                Location = new Point(konumX, 14)
            };
            var etiket = new Label
            {
                Text = metin,
                AutoSize = true,
                Font = new Font("Segoe UI", 9.5F),
                ForeColor = Color.FromArgb(50, 50, 50),
                Location = new Point(konumX + 24, 14)
            };
            pnlRenkAciklamasi.Controls.Add(kutu);
            pnlRenkAciklamasi.Controls.Add(etiket);
            konumX += 130;
        }
    }

    private void KoltuklariYukleVeYenile()
    {
        try
        {
            _koltuklar = _etkinlikServisi.KoltuklariGetir(_etkinlik.EtkinlikId);
            koltukHaritasi.HaritayiYukle(_etkinlik, _koltuklar);
            KoltukSayaclariniGuncelle();
            SepetOzetiniGuncelle();
        }
        catch (Exception hata)
        {
            MessageBox.Show(
                $"Salon koltukları yüklenirken hata oluştu:\n{hata.Message}",
                "Hata",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
        }
    }

    private void koltukHaritasi_KoltukTiklandi(object? gonderen, Koltuk tiklananKoltuk)
    {
        try
        {
            if (tiklananKoltuk.Durum == KoltukDurumu.Satildi)
            {
                MessageBox.Show(
                    "Bu koltuk zaten satılmış olduğu için seçilemez.",
                    "Koltuk Satılmış",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
                return;
            }

            if (tiklananKoltuk.Durum == KoltukDurumu.Kilitli)
            {
                _sepet.BiletCikar(tiklananKoltuk.KoltukId);
                tiklananKoltuk.SerbestBirak();

                if (_sepet.BiletSayisi == 0)
                {
                    zamanlayiciRezervasyon.Stop();
                }
            }
            else
            {
                // [OOP - Çok Biçimlilik (Polymorphism)]: Koltuğun türüne göre VipBilet veya NormalBilet
                // nesnesi oluşturulur ancak ortak üst sınıf olan 'Bilet' referansıyla sepete eklenir.
                Bilet bilet = tiklananKoltuk.Tur == BiletTuru.VIP
                    ? new VipBilet(tiklananKoltuk, _etkinlik.TemelFiyat)
                    : new NormalBilet(tiklananKoltuk, _etkinlik.TemelFiyat);

                _sepet.BiletEkle(bilet);
                tiklananKoltuk.Kilitle();

                if (!zamanlayiciRezervasyon.Enabled)
                {
                    zamanlayiciRezervasyon.Start();
                }
            }

            koltukHaritasi.HaritayiYenile();
            KoltukSayaclariniGuncelle();
            SepetOzetiniGuncelle();
        }
        catch (Exception hata)
        {
            MessageBox.Show(hata.Message, "Koltuk Seçimi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }

    private void KoltukSayaclariniGuncelle()
    {
        int toplam = _koltuklar.Count;
        int satilan = _koltuklar.Count(k => k.Durum == KoltukDurumu.Satildi);
        int bos = toplam - satilan;

        lblKapasite.Text = $"Kapasite: {toplam}";
        lblBosKoltuklar.Text = $"Boş: {bos}";
        lblSatilanKoltuklar.Text = $"Satılan: {satilan}";
    }

    private void SepetOzetiniGuncelle()
    {
        lstSeciliKoltuklar.Items.Clear();
        foreach (Bilet bilet in _sepet.Biletler)
        {
            decimal nihaiFiyat = _sepet.NihaiBiletFiyatiniAl(bilet);
            lstSeciliKoltuklar.Items.Add(
                $"{bilet.Koltuk.KoltukNumarasi} ({bilet.Koltuk.BlokAdi} Blok, Sıra {bilet.Koltuk.SiraNumarasi}) - {bilet.Koltuk.Tur} - {nihaiFiyat:N2} TL");
        }

        lblBiletSayisi.Text = $"Seçili Bilet: {_sepet.BiletSayisi}";
        lblAraToplam.Text = $"Ara Toplam: {_sepet.AraToplamHesapla():N2} TL";
        lblIndirim.Text = $"Erken Rezervasyon İndirimi: -{_sepet.IndirimHesapla():N2} TL";
        lblToplamFiyat.Text = $"Toplam: {_sepet.ToplamHesapla():N2} TL";

        KalanSureEtiketiniGuncelle();
    }

    private void KalanSureEtiketiniGuncelle()
    {
        if (_sepet.BiletSayisi == 0 || !_sepet.BitisZamani.HasValue)
        {
            lblKalanSure.Text = "Kalan Süre: --:--";
            return;
        }

        TimeSpan kalanSure = _sepet.KalanSureyiAl();
        lblKalanSure.Text = $"Kalan Süre: {kalanSure.Minutes:D2}:{kalanSure.Seconds:D2}";
    }

    private void zamanlayiciRezervasyon_Tik(object? gonderen, EventArgs e)
    {
        if (_sepet.SuresiDolduMu())
        {
            zamanlayiciRezervasyon.Stop();
            SepetKoltuklariniSerbestBirak();
            _sepet.Temizle();
            koltukHaritasi.HaritayiYenile();
            KoltukSayaclariniGuncelle();
            SepetOzetiniGuncelle();

            MessageBox.Show(
                "2 dakikalık rezervasyon süreniz dolduğu için seçili koltuklar serbest bırakıldı.",
                "Süre Doldu",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning);
            return;
        }

        KalanSureEtiketiniGuncelle();
    }

    private void SepetKoltuklariniSerbestBirak()
    {
        foreach (Bilet bilet in _sepet.Biletler)
        {
            if (bilet.Koltuk.Durum == KoltukDurumu.Kilitli)
            {
                bilet.Koltuk.SerbestBirak();
            }
        }
    }

    private void btnTemizle_Tiklandi(object? gonderen, EventArgs e)
    {
        zamanlayiciRezervasyon.Stop();
        SepetKoltuklariniSerbestBirak();
        _sepet.Temizle();
        koltukHaritasi.HaritayiYenile();
        KoltukSayaclariniGuncelle();
        SepetOzetiniGuncelle();
    }

    private void btnSatinAl_Tiklandi(object? gonderen, EventArgs e)
    {
        var musteri = new Musteri(txtAdSoyad.Text, txtEposta.Text);
        if (!musteri.GecerliMi())
        {
            MessageBox.Show(
                "Lütfen geçerli bir ad soyad ve e-posta adresi giriniz.",
                "Geçersiz Müşteri Bilgisi",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning);
            return;
        }

        if (_sepet.BiletSayisi == 0)
        {
            MessageBox.Show(
                "Satın alma işlemi için en az bir koltuk seçmelisiniz.",
                "Sepet Boş",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning);
            return;
        }

        if (_sepet.SuresiDolduMu())
        {
            zamanlayiciRezervasyon.Stop();
            SepetKoltuklariniSerbestBirak();
            _sepet.Temizle();
            koltukHaritasi.HaritayiYenile();
            SepetOzetiniGuncelle();

            MessageBox.Show(
                "Rezervasyon süreniz dolmuştur. Lütfen koltukları yeniden seçiniz.",
                "Süre Doldu",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning);
            return;
        }

        KontrollerinDurumunuAyarla(false);

        try
        {
            bool basariliMi = _rezervasyonServisi.BiletleriSatinAl(musteri, _sepet);
            if (basariliMi)
            {
                foreach (Bilet bilet in _sepet.Biletler)
                {
                    bilet.Koltuk.Sat();
                }

                decimal odenenToplam = _sepet.ToplamHesapla();
                int biletAdedi = _sepet.BiletSayisi;

                zamanlayiciRezervasyon.Stop();
                _sepet.Temizle();
                koltukHaritasi.HaritayiYenile();
                KoltukSayaclariniGuncelle();
                SepetOzetiniGuncelle();

                MessageBox.Show(
                    $"Satın alma işlemi başarıyla tamamlandı!\n\nBilet Adedi: {biletAdedi}\nÖdenen Tutar: {odenenToplam:N2} TL",
                    "Satın Alma Başarılı",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
        }
        catch (SqlException hata)
        {
            MessageBox.Show(
                $"Veritabanı işlemi sırasında hata oluştu:\n{hata.Message}",
                "Veritabanı Hatası",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
        }
        catch (Exception hata)
        {
            MessageBox.Show(
                hata.Message,
                "Satın Alma Hatası",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning);
        }
        finally
        {
            KontrollerinDurumunuAyarla(true);
        }
    }

    private void KontrollerinDurumunuAyarla(bool aktifMi)
    {
        btnSatinAl.Enabled = aktifMi;
        btnTemizle.Enabled = aktifMi;
        btnGeri.Enabled = aktifMi;
        koltukHaritasi.Enabled = aktifMi;
        txtAdSoyad.Enabled = aktifMi;
        txtEposta.Enabled = aktifMi;
    }

    private void btnGeri_Tiklandi(object? gonderen, EventArgs e)
    {
        Close();
    }

    private void RezervasyonFormu_Kapaniyor(object? gonderen, FormClosingEventArgs e)
    {
        zamanlayiciRezervasyon.Stop();
        SepetKoltuklariniSerbestBirak();
        _sepet.Temizle();
    }
}
