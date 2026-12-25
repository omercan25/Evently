namespace Evently.Models;

/* Etkinlik bilgilerini ve salon haritası boyutlarını temsil eder.
   [OOP - Tek Sorumluluk İlkesi (SRP)]: Etkinliğe ait verileri ve etkinliğin gelecekte olup olmadığı
   (IsUpcoming) iş kuralını kendi bünyesinde barındırır. */
public class Event
{
    public int EventId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Category { get; set; } = string.Empty;
    public DateTime EventDate { get; set; }
    public string Venue { get; set; } = string.Empty;
    public string Hall { get; set; } = string.Empty;
    public decimal BasePrice { get; set; }
    public string StagePosition { get; set; } = "Top";
    public int MapWidth { get; set; }
    public int MapHeight { get; set; }

    // Salon kapasitesi ilgili etkinliğin toplam koltuk sayısından hesaplanır.
    public int Capacity { get; set; }

    public Event()
    {
    }

    // Etkinliğin gelecekte olup olmadığını kontrol eder (Türkiye yerel saatine göre).
    public bool IsUpcoming()
    {
        return EventDate > DateTime.Now;
    }
}
