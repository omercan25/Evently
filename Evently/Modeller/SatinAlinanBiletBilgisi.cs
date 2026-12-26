namespace Evently.Modeller;

// Ana menüde satılan biletlerin özet bilgilerini listelemek için kullanılan model sınıfı.
public class SatinAlinanBiletBilgisi
{
    public int BiletId { get; set; }
    public string MusteriAdi { get; set; } = string.Empty;
    public string MusteriEposta { get; set; } = string.Empty;
    public string EtkinlikAdi { get; set; } = string.Empty;
    public string KoltukNumarasi { get; set; } = string.Empty;
    public string BiletTuru { get; set; } = string.Empty;
    public decimal NihaiFiyat { get; set; }
    public DateTime SatinAlmaTarihi { get; set; }
}
