using Evently.Modeller;
using Evently.Servisler;

namespace Evently.Formlar
{
    public partial class AnaForm : Form
    {
        private readonly EtkinlikServisi _etkinlikServisi = new();
        private readonly RezervasyonServisi _rezervasyonServisi = new();

        private List<Etkinlik> _etkinlikler = new();
        private Panel? _seciliKart;

        public AnaForm()
        {
            InitializeComponent();
            dgvSatilanBiletler.AutoGenerateColumns = false;
        }

        private void AnaForm_Yuklendi(object gonderen, EventArgs e)
        {
            VeritabanindanVerileriYukle();
        }

        private void VeritabanindanVerileriYukle()
        {
            try
            {
                _etkinlikler = _etkinlikServisi.EtkinlikleriGetir();
                dgvSatilanBiletler.DataSource = _rezervasyonServisi.SatilanBiletleriGetir();

                // Kartlardaki tarih, mekân ve fiyat bilgileri veritabanındaki güncel değerlerle doldurulur.
                KartiDoldur(kartRammstein, lblRammsteinAd, lblRammsteinBilgi, lblRammsteinMekan, lblRammsteinFiyat);
                KartiDoldur(kartHamlet, lblHamletAd, lblHamletBilgi, lblHamletMekan, lblHamletFiyat);
                KartiDoldur(kartTech27, lblTech27Ad, lblTech27Bilgi, lblTech27Mekan, lblTech27Fiyat);
                KartiDoldur(kartCaz, lblCazAd, lblCazBilgi, lblCazMekan, lblCazFiyat);
                KartiDoldur(kartAleksandrov, lblAleksandrovAd, lblAleksandrovBilgi, lblAleksandrovMekan, lblAleksandrovFiyat);
                KartiDoldur(kartTolgshow, lblTolgshowAd, lblTolgshowBilgi, lblTolgshowMekan, lblTolgshowFiyat);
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

        private void KartiDoldur(Panel kart, Label lblAd, Label lblBilgi, Label lblMekan, Label lblFiyat)
        {
            Etkinlik? etkinlik = KartinEtkinliginiBul(kart);
            if (etkinlik == null)
            {
                return;
            }

            lblAd.Text = etkinlik.Ad;
            lblBilgi.Text = $"{etkinlik.Kategori}  |  {etkinlik.EtkinlikTarihi:dd.MM.yyyy HH:mm}";
            lblMekan.Text = etkinlik.Mekan;
            lblFiyat.Text = $"Başlangıç: {etkinlik.TemelFiyat:N2} TL";
        }

        // Her kartın Tag özelliğine tasarım ekranında ilgili etkinliğin numarası yazılmıştır.
        private Etkinlik? KartinEtkinliginiBul(Panel kart)
        {
            int etkinlikId = Convert.ToInt32(kart.Tag);
            return _etkinlikler.FirstOrDefault(e => e.EtkinlikId == etkinlikId);
        }

        // Tıklanan kontrol kartın kendisi ya da kartın içindeki bir resim/etiket olabilir.
        private static Panel TiklananKart(object gonderen)
        {
            Control kontrol = (Control)gonderen;
            return kontrol as Panel ?? (Panel)kontrol.Parent!;
        }

        private void Kart_Tiklandi(object gonderen, EventArgs e)
        {
            KartiSec(TiklananKart(gonderen));
        }

        private void Kart_CiftTiklandi(object gonderen, EventArgs e)
        {
            KartiSec(TiklananKart(gonderen));
            SeciliEtkinligiAc();
        }

        private void KartiSec(Panel kart)
        {
            if (_seciliKart != null)
            {
                _seciliKart.BackColor = Color.White;
            }

            _seciliKart = kart;
            kart.BackColor = Color.FromArgb(228, 238, 248);
        }

        private void sekmeAna_SeciliSekmeDegisti(object gonderen, EventArgs e)
        {
            bool satilanBiletlerSekmesiMi = sekmeAna.SelectedTab == sekmeSatilanBiletler;

            btnEtkinlikSec.Visible = !satilanBiletlerSekmesiMi;
            btnBiletIptal.Visible = satilanBiletlerSekmesiMi;
        }

        private void btnEtkinlikSec_Tiklandi(object gonderen, EventArgs e)
        {
            SeciliEtkinligiAc();
        }

        private void btnBiletIptal_Tiklandi(object gonderen, EventArgs e)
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
            Etkinlik? seciliEtkinlik = _seciliKart == null ? null : KartinEtkinliginiBul(_seciliKart);

            if (seciliEtkinlik == null)
            {
                MessageBox.Show(
                    "Lütfen koltuk seçimi yapmak için listeden bir etkinlik seçiniz.",
                    "Uyarı",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            if (!seciliEtkinlik.GelecekteMi())
            {
                MessageBox.Show(
                    "Geçmiş tarihli etkinlikler için bilet satın alma işlemi yapılamaz.",
                    "Etkinlik Geçmiş",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            using var rezervasyonFormu = new RezervasyonFormu(seciliEtkinlik);
            Hide();
            rezervasyonFormu.ShowDialog(this);
            Show();
            VeritabanindanVerileriYukle();
        }

        private void flpEtkinlikler_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}
