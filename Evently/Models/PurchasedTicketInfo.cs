namespace Evently.Models;

// Ana menüde satılan biletlerin özet bilgilerini listelemek için kullanılan model sınıfı.
public class PurchasedTicketInfo
{
    public int TicketId { get; set; }
    public string CustomerName { get; set; } = string.Empty;
    public string CustomerEmail { get; set; } = string.Empty;
    public string EventName { get; set; } = string.Empty;
    public string SeatNumber { get; set; } = string.Empty;
    public string TicketType { get; set; } = string.Empty;
    public decimal FinalPrice { get; set; }
    public DateTime PurchaseDate { get; set; }
}
