namespace Evently.Modeller;

/* Etkinlik bilgilerini ve salon haritası boyutlarını temsil eder.
   [OOP - Tek Sorumluluk İlkesi (SRP)]: Etkinliğe ait verileri ve etkinliğin gelecekte olup olmadığı
   (GelecekteMi) iş kuralını kendi bünyesinde barındırır. */
public class Etkinlik
{
    public int EtkinlikId { get; set; }
    public string Ad { get; set; } = string.Empty;
    public string Kategori { get; set; } = string.Empty;
    public DateTime EtkinlikTarihi { get; set; }
    public string Mekan { get; set; } = string.Empty;
    public string Salon { get; set; } = string.Empty;
    public decimal TemelFiyat { get; set; }
    public string SahneKonumu { get; set; } = "Ust";
    public int HaritaGenisligi { get; set; }
    public int HaritaYuksekligi { get; set; }

    // Salon kapasitesi ilgili etkinliğin toplam koltuk sayısından hesaplanır.
    public int Kapasite { get; set; }

    public Etkinlik()
    {
    }

    // Etkinliğin gelecekte olup olmadığını kontrol eder (Türkiye yerel saatine göre).
    public bool GelecekteMi()
    {
        return EtkinlikTarihi > DateTime.Now;
    }
}
