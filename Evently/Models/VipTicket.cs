namespace Evently.Models;

/* VIP koltuklar için bilet sınıfı (Temel fiyat x 2).
   [OOP - Kalıtım (Inheritance)]: Ticket soyut sınıfından türetilmiştir */
public class VipTicket : Ticket
{
    public VipTicket(Seat seat, decimal basePrice) : base(seat, basePrice)
    {
    }

    /* [OOP - Çok Biçimlilik (Polymorphism)]: Ticket sınıfındaki CalculatePrice() metodunu
       VIP bilet kuralına (Temel fiyat x 2) göre override eder. Sepet hesaplamasında aynı Ticket
       referansı üzerinden farklı fiyatlar bu sayede elde edilir */
    public override decimal CalculatePrice()
    {
        return Math.Round(BasePrice * 2m, 2, MidpointRounding.AwayFromZero);
    }
}
