namespace Evently.Models;

/* Tüm bilet türleri için soyut (abstract) temel sınıf.
   [OOP - Soyutlama (Abstraction)]: Bu sınıf doğrudan 'new Ticket(...)' şeklinde örneklenemez.
   Yalnızca alt sınıflar (NormalTicket, VipTicket) için ortak şablonu ve zorunlu sözleşmeyi tanımlar.
   [OOP - Kapsülleme (Encapsulation)]: Seat ve BasePrice yalnızca okunabilir (get) olarak tanımlanmıştır;
   nesne oluşturulduktan sonra dışarıdan değiştirilemez. */
public abstract class Ticket
{
    public Seat Seat { get; }
    public decimal BasePrice { get; }

    // Protected yapıcı metot: Yalnızca bu sınıftan kalıtım alan alt sınıflar tarafından çağrılabilir.
    protected Ticket(Seat seat, decimal basePrice)
    {
        Seat = seat ?? throw new ArgumentNullException(nameof(seat), "Koltuk bilgisi boş olamaz.");

        if (basePrice <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(basePrice), "Temel fiyat sıfırdan büyük olmalıdır.");
        }

        BasePrice = basePrice;
    }

    /* [OOP - Çok Biçimlilik (Polymorphism) & Soyutlama (Abstraction)]:
       Gövdesi olmayan soyut metottur. Her alt sınıf kendi bilet türüne göre fiyat hesaplama
       kuralını bu metodu override ederek (ezerek) uygulamak zorundadır. */
    public abstract decimal CalculatePrice();
}
