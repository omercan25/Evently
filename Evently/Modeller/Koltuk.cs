using Evently.Enumlar;

namespace Evently.Modeller;

/* Salon içerisindeki tekil bir koltuğu ve fiziksel konumunu temsil eder.
   Durum geçişleri kapsülleme (encapsulation) ile korunur. */
public class Koltuk
{
    public int KoltukId { get; set; }
    public int EtkinlikId { get; set; }
    public string KoltukNumarasi { get; set; } = string.Empty;
    public string BlokAdi { get; set; } = string.Empty;
    public int SiraNumarasi { get; set; }
    public BiletTuru Tur { get; set; }

    /* [OOP - Kapsülleme (Encapsulation)]:
       Durum özelliği 'private set' ile dış dünyaya kapatılmıştır.
       Böylece koltuk durumu dışarıdan kontrolsüzce (ör. satılmış bir koltuğu tekrar boş yaparak)
       değiştirilemez; yalnızca Kilitle(), SerbestBirak() ve Sat() metotlarındaki iş kurallarıyla güncellenir. */
    public KoltukDurumu Durum { get; private set; } = KoltukDurumu.Bos;

    public int KonumX { get; set; }
    public int KonumY { get; set; }
    public float DonusAcisi { get; set; }

    public Koltuk()
    {
    }

    public bool BosMu()
    {
        return Durum == KoltukDurumu.Bos;
    }

    // Boş olan koltuğu geçici olarak kilitler (sepete ekleme).
    public void Kilitle()
    {
        if (Durum == KoltukDurumu.Satildi)
        {
            throw new InvalidOperationException("Satılmış bir koltuk seçilemez.");
        }

        if (Durum == KoltukDurumu.Kilitli)
        {
            throw new InvalidOperationException("Bu koltuk zaten seçili durumda.");
        }

        Durum = KoltukDurumu.Kilitli;
    }

    // Kilitli koltuğu tekrar boş duruma getirir (sepetten çıkarma veya süre dolumu).
    public void SerbestBirak()
    {
        if (Durum == KoltukDurumu.Satildi)
        {
            throw new InvalidOperationException("Satılmış bir koltuk serbest bırakılamaz.");
        }

        Durum = KoltukDurumu.Bos;
    }

    // Koltuğu satılmış olarak işaretler.
    public void Sat()
    {
        if (Durum == KoltukDurumu.Satildi)
        {
            throw new InvalidOperationException("Bu koltuk zaten satılmış.");
        }

        Durum = KoltukDurumu.Satildi;
    }
}
