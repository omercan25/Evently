namespace Evently.Modeller;

/* Sepet yönetimi, erken rezervasyon indirimi ve 2 dakikalık geçici rezervasyon süresini yönetir.
   [OOP - Tek Sorumluluk İlkesi (SRP)]: Yalnızca sepet ve fiyat/indirim hesaplama mantığından sorumludur;
   veritabanı veya arayüz kodu içermez.
   [OOP - Bileşim (Composition)]: Sepet sınıfı içinde Etkinlik ve Bilet nesnelerini barındırarak ("has-a" ilişkisi)
   daha karmaşık bir iş yapısını oluşturur. */
public class Sepet
{
    private const int RezervasyonDakikasi = 2;
    private const decimal ErkenRezervasyonIndirimOrani = 0.25m;
    private const int ErkenRezervasyonMinimumGun = 15;

    // [OOP - Kapsülleme (Encapsulation)]: İç liste private tutulur, dışarıya yalnızca salt-okunur (IReadOnlyList)
    // olarak açılır. Böylece BiletEkle/BiletCikar metotları atlanarak sepete doğrudan müdahale edilemez.
    private readonly List<Bilet> _biletler = new();

    public Etkinlik Etkinlik { get; }
    public IReadOnlyList<Bilet> Biletler => _biletler.AsReadOnly();
    public DateTime? BitisZamani { get; private set; }
    public int BiletSayisi => _biletler.Count;

    public Sepet(Etkinlik etkinlik)
    {
        Etkinlik = etkinlik ?? throw new ArgumentNullException(nameof(etkinlik), "Etkinlik bilgisi boş olamaz.");
    }

    // Sepete bilet ekler. İlk bilet eklendiğinde 2 dakikalık UTC rezervasyon süresi başlar.
    public void BiletEkle(Bilet bilet)
    {
        if (bilet == null)
        {
            throw new ArgumentNullException(nameof(bilet), "Bilet bilgisi boş olamaz.");
        }

        if (bilet.Koltuk.EtkinlikId != Etkinlik.EtkinlikId)
        {
            throw new InvalidOperationException("Farklı bir etkinliğe ait koltuk aynı sepete eklenemez.");
        }

        if (_biletler.Any(b => b.Koltuk.KoltukId == bilet.Koltuk.KoltukId))
        {
            throw new InvalidOperationException("Bu koltuk zaten sepette bulunmaktadır.");
        }

        // İlk koltuk seçildiğinde 2 dakikalık süre başlar; yeni koltuk eklenmesi süreyi uzatmaz.
        if (_biletler.Count == 0)
        {
            BitisZamani = DateTime.UtcNow.AddMinutes(RezervasyonDakikasi);
        }

        _biletler.Add(bilet);
    }

    // Belirtilen koltuğu sepetten çıkarır. Son koltuk çıkarıldığında süre sıfırlanır.
    public bool BiletCikar(int koltukId)
    {
        var bilet = _biletler.FirstOrDefault(b => b.Koltuk.KoltukId == koltukId);
        if (bilet == null)
        {
            return false;
        }

        _biletler.Remove(bilet);

        if (_biletler.Count == 0)
        {
            BitisZamani = null;
        }

        return true;
    }

    /// İndirim öncesi ara toplamı hesaplar.
    /// [OOP - Çok Biçimlilik (Polymorphism) Kullanımı]: b.FiyatHesapla() çağrısı, biletin çalışma
    /// zamanındaki gerçek türüne göre (NormalBilet veya VipBilet) otomatik olarak doğru metodu çalıştırır.
    public decimal AraToplamHesapla()
    {
        return _biletler.Sum(b => b.FiyatHesapla());
    }

    /// Etkinliğe en az 15 gün varsa %25 erken rezervasyon indirimi uygular.
    public decimal IndirimHesapla()
    {
        if (_biletler.Count == 0)
        {
            return 0m;
        }

        return _biletler.Sum(b => b.FiyatHesapla() - NihaiBiletFiyatiniAl(b));
    }

    /// İndirim düşüldükten sonraki nihai toplam tutarı hesaplar.
    /// Veritabanına kaydedilecek bireysel bilet fiyatlarının toplamına birebir eşittir.
    public decimal ToplamHesapla()
    {
        return _biletler.Sum(NihaiBiletFiyatiniAl);
    }

    /// Tekil bir biletin indirimli nihai fiyatını 2 ondalık basamağa yuvarlayarak döndürür.
    public decimal NihaiBiletFiyatiniAl(Bilet bilet)
    {
        if (bilet == null)
        {
            throw new ArgumentNullException(nameof(bilet));
        }

        decimal fiyat = bilet.FiyatHesapla();
        if (ErkenRezervasyonaUygunMu())
        {
            fiyat *= (1m - ErkenRezervasyonIndirimOrani);
        }

        return Math.Round(fiyat, 2, MidpointRounding.AwayFromZero);
    }

    public bool ErkenRezervasyonaUygunMu()
    {
        return (Etkinlik.EtkinlikTarihi - DateTime.Now).TotalDays >= ErkenRezervasyonMinimumGun;
    }

    public bool SuresiDolduMu()
    {
        return BitisZamani.HasValue && DateTime.UtcNow >= BitisZamani.Value;
    }

    public TimeSpan KalanSureyiAl()
    {
        if (!BitisZamani.HasValue)
        {
            return TimeSpan.Zero;
        }

        TimeSpan kalanSure = BitisZamani.Value - DateTime.UtcNow;
        return kalanSure > TimeSpan.Zero ? kalanSure : TimeSpan.Zero;
    }

    public void Temizle()
    {
        _biletler.Clear();
        BitisZamani = null;
    }
}
