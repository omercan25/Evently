using System.ComponentModel;
using System.Drawing.Drawing2D;
using Evently.Enumlar;
using Evently.Modeller;

namespace Evently.Kontroller;

/* GDI+ kullanarak etkinliğe özel salon oturma planını dinamik olarak çizen UserControl.
   [OOP - Kalıtım (Inheritance)]: Windows Forms'un UserControl sınıfından kalıtım alarak yeniden
   kullanılabilir bir özel görsel bileşen haline gelir.
   [OOP - Tek Sorumluluk İlkesi (SRP)]: Yalnızca koltuk haritasının çizimi (GDI+) ve fare etkileşiminden
   sorumludur; fiyat hesaplama veya veritabanı işlemleri yapmaz. */
public class KoltukHaritasiKontrolu : UserControl
{
    private const float KoltukGenisligi = 34f;
    private const float KoltukYuksekligi = 28f;
    private const float KenarBoslugu = 20f;

    private Koltuk? _uzerindekiKoltuk;

    [Browsable(false)]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public List<Koltuk> Koltuklar { get; private set; } = new();

    [Browsable(false)]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public string SahneKonumu { get; private set; } = "Ust";

    [Browsable(false)]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public int HaritaGenisligi { get; private set; } = 800;

    [Browsable(false)]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public int HaritaYuksekligi { get; private set; } = 600;

    public event EventHandler<Koltuk>? KoltukTiklandi;

    public KoltukHaritasiKontrolu()
    {
        DoubleBuffered = true;
        ResizeRedraw = true;
        BackColor = Color.White;
    }

    public void HaritayiYukle(Etkinlik etkinlik, List<Koltuk> koltuklar)
    {
        if (etkinlik == null)
        {
            throw new ArgumentNullException(nameof(etkinlik));
        }

        if (etkinlik.HaritaGenisligi <= 0 || etkinlik.HaritaYuksekligi <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(etkinlik), "Salon haritası boyutları pozitif olmalıdır.");
        }

        Koltuklar = koltuklar ?? throw new ArgumentNullException(nameof(koltuklar));
        SahneKonumu = etkinlik.SahneKonumu;
        HaritaGenisligi = etkinlik.HaritaGenisligi;
        HaritaYuksekligi = etkinlik.HaritaYuksekligi;
        _uzerindekiKoltuk = null;

        Invalidate();
    }

    public void HaritayiYenile()
    {
        Invalidate();
    }

    /* [OOP - Çok Biçimlilik (Polymorphism)]: UserControl temel sınıfındaki OnPaint metodunu override ederek
       bileşen her yeniden çizildiğinde özel GDI+ sahne ve koltuk çizimlerimizin çalışmasını sağlar. */
    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);

        Graphics grafik = e.Graphics;
        grafik.SmoothingMode = SmoothingMode.AntiAlias;
        grafik.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;

        if (HaritaGenisligi <= 0 || HaritaYuksekligi <= 0)
        {
            return;
        }

        var (olcek, kaydirmaX, kaydirmaY) = DonusumuHesapla();

        GraphicsState grafikDurumu = grafik.Save();
        grafik.TranslateTransform(kaydirmaX, kaydirmaY);
        grafik.ScaleTransform(olcek, olcek);

        SahneyiCiz(grafik);
        KoltuklariCiz(grafik);

        grafik.Restore(grafikDurumu);
    }

    public void SahneyiCiz(Graphics grafik)
    {
        float sahneGenisligi = HaritaGenisligi * 0.56f;
        float sahneYuksekligi = 46f;
        float sahneX = (HaritaGenisligi - sahneGenisligi) / 2f;
        float sahneY = string.Equals(SahneKonumu, "Alt", StringComparison.OrdinalIgnoreCase)
            ? HaritaYuksekligi - sahneYuksekligi - 24f
            : 24f;

        RectangleF sahneAlani = new(sahneX, sahneY, sahneGenisligi, sahneYuksekligi);

        using GraphicsPath yol = YuvarlatilmisDikdortgenOlustur(sahneAlani, 10f);
        using SolidBrush sahneFircasi = new(Color.FromArgb(38, 60, 88));
        using Pen sahneKalemi = new(Color.FromArgb(24, 40, 60), 2f);
        using Font sahneYaziTipi = new("Segoe UI", 12f, FontStyle.Bold);
        using SolidBrush yaziFircasi = new(Color.White);
        using StringFormat hizalama = new()
        {
            Alignment = StringAlignment.Center,
            LineAlignment = StringAlignment.Center
        };

        grafik.FillPath(sahneFircasi, yol);
        grafik.DrawPath(sahneKalemi, yol);
        grafik.DrawString("SAHNE", sahneYaziTipi, yaziFircasi, sahneAlani, hizalama);
    }

    public void KoltuklariCiz(Graphics grafik)
    {
        using Font koltukYaziTipi = new("Segoe UI", 7.5f, FontStyle.Bold);
        using StringFormat hizalama = new()
        {
            Alignment = StringAlignment.Center,
            LineAlignment = StringAlignment.Center
        };

        foreach (Koltuk koltuk in Koltuklar)
        {
            if (koltuk.KonumX < 0 || koltuk.KonumY < 0 || koltuk.KonumX > HaritaGenisligi || koltuk.KonumY > HaritaYuksekligi)
            {
                continue;
            }

            GraphicsState koltukDurumu = grafik.Save();
            grafik.TranslateTransform(koltuk.KonumX, koltuk.KonumY);
            grafik.RotateTransform(koltuk.DonusAcisi);

            RectangleF alan = new(-KoltukGenisligi / 2f, -KoltukYuksekligi / 2f, KoltukGenisligi, KoltukYuksekligi);
            Color dolguRengi = KoltukRenginiAl(koltuk);
            bool uzerindeMi = _uzerindekiKoltuk?.KoltukId == koltuk.KoltukId && koltuk.Durum != KoltukDurumu.Satildi;

            using GraphicsPath yol = YuvarlatilmisDikdortgenOlustur(alan, 5f);
            using SolidBrush firca = new(dolguRengi);
            using Pen kenarKalemi = new(
                uzerindeMi ? Color.FromArgb(38, 60, 88) : Color.FromArgb(60, 0, 0, 0),
                uzerindeMi ? 2.2f : 1f);

            grafik.FillPath(firca, yol);
            grafik.DrawPath(kenarKalemi, yol);

            Color yaziRengi = koltuk.Durum == KoltukDurumu.Satildi ? Color.FromArgb(60, 60, 60) : Color.White;
            using SolidBrush yaziFircasi = new(yaziRengi);
            grafik.DrawString(koltuk.KoltukNumarasi, koltukYaziTipi, yaziFircasi, alan, hizalama);

            grafik.Restore(koltukDurumu);
        }
    }

    public Color KoltukRenginiAl(Koltuk koltuk)
    {
        return koltuk.Durum switch
        {
            KoltukDurumu.Satildi => Color.FromArgb(160, 174, 192), // Gri
            KoltukDurumu.Kilitli => Color.FromArgb(47, 133, 90),   // Yeşil
            _ => koltuk.Tur == BiletTuru.VIP
                ? Color.FromArgb(242, 183, 5)                      // Altın sarısı
                : Color.FromArgb(43, 108, 176)                     // Mavi
        };
    }

    public Koltuk? NoktadakiKoltuguBul(Point nokta)
    {
        if (Koltuklar.Count == 0 || HaritaGenisligi <= 0 || HaritaYuksekligi <= 0)
        {
            return null;
        }

        var (olcek, kaydirmaX, kaydirmaY) = DonusumuHesapla();
        float haritaX = (nokta.X - kaydirmaX) / olcek;
        float haritaY = (nokta.Y - kaydirmaY) / olcek;

        for (int i = Koltuklar.Count - 1; i >= 0; i--)
        {
            Koltuk koltuk = Koltuklar[i];
            float farkX = haritaX - koltuk.KonumX;
            float farkY = haritaY - koltuk.KonumY;

            double radyan = -koltuk.DonusAcisi * Math.PI / 180.0;
            float yerelX = (float)(farkX * Math.Cos(radyan) - farkY * Math.Sin(radyan));
            float yerelY = (float)(farkX * Math.Sin(radyan) + farkY * Math.Cos(radyan));

            if (Math.Abs(yerelX) <= KoltukGenisligi / 2f && Math.Abs(yerelY) <= KoltukYuksekligi / 2f)
            {
                return koltuk;
            }
        }

        return null;
    }

    protected override void OnMouseClick(MouseEventArgs e)
    {
        base.OnMouseClick(e);
        if (e.Button != MouseButtons.Left)
        {
            return;
        }

        Koltuk? tiklananKoltuk = NoktadakiKoltuguBul(e.Location);
        if (tiklananKoltuk == null)
        {
            return;
        }

        KoltukTiklandi?.Invoke(this, tiklananKoltuk);
    }

    protected override void OnMouseMove(MouseEventArgs e)
    {
        base.OnMouseMove(e);

        Koltuk? koltuk = NoktadakiKoltuguBul(e.Location);

        if (koltuk == _uzerindekiKoltuk)
        {
            return;
        }

        _uzerindekiKoltuk = koltuk;

        Cursor = koltuk != null && koltuk.Durum != KoltukDurumu.Satildi
            ? Cursors.Hand
            : Cursors.Default;

        Invalidate();
    }

    protected override void OnMouseLeave(EventArgs e)
    {
        base.OnMouseLeave(e);

        _uzerindekiKoltuk = null;
        Cursor = Cursors.Default;

        Invalidate();
    }

    private (float olcek, float kaydirmaX, float kaydirmaY) DonusumuHesapla()
    {
        float uygunGenislik = Math.Max(1f, Width - KenarBoslugu * 2f);
        float uygunYukseklik = Math.Max(1f, Height - KenarBoslugu * 2f);

        float olcek = Math.Min(uygunGenislik / HaritaGenisligi, uygunYukseklik / HaritaYuksekligi);
        float cizilenGenislik = HaritaGenisligi * olcek;
        float cizilenYukseklik = HaritaYuksekligi * olcek;

        float kaydirmaX = (Width - cizilenGenislik) / 2f;
        float kaydirmaY = (Height - cizilenYukseklik) / 2f;

        return (olcek, kaydirmaX, kaydirmaY);
    }

    private void InitializeComponent()
    {
    }

    private static GraphicsPath YuvarlatilmisDikdortgenOlustur(RectangleF dikdortgen, float yaricap)
    {
        float cap = yaricap * 2f;
        GraphicsPath yol = new();

        yol.AddArc(dikdortgen.X, dikdortgen.Y, cap, cap, 180, 90);
        yol.AddArc(dikdortgen.Right - cap, dikdortgen.Y, cap, cap, 270, 90);
        yol.AddArc(dikdortgen.Right - cap, dikdortgen.Bottom - cap, cap, cap, 0, 90);
        yol.AddArc(dikdortgen.X, dikdortgen.Bottom - cap, cap, cap, 90, 90);
        yol.CloseFigure();

        return yol;
    }
}
