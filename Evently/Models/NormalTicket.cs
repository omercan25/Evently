namespace Evently.Models;

/* Normal koltuklar için bilet sınıfı (Temel fiyat x 1).
   [OOP - Kalıtım (Inheritance)]: Ticket soyut sınıfından miras alır ve Seat, BasePrice özelliklerini devralır. */
public class NormalTicket : Ticket
{
    public NormalTicket(Seat seat, decimal basePrice) : base(seat, basePrice)
    {
    }

    /* [OOP - Çok Biçimlilik (Polymorphism)]: Ticket sınıfındaki soyut CalculatePrice() metodunu
       Normal bilet kuralına (Temel fiyat x 1) göre override eder. */
    public override decimal CalculatePrice()
    {
        return Math.Round(BasePrice * 1m, 2, MidpointRounding.AwayFromZero);
    }
}
