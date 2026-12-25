namespace Evently.Models;

/* Sepet yönetimi, erken rezervasyon indirimi ve 2 dakikalık geçici rezervasyon süresini yönetir.
   [OOP - Tek Sorumluluk İlkesi (SRP)]: Yalnızca sepet ve fiyat/indirim hesaplama mantığından sorumludur;
   veritabanı veya arayüz kodu içermez.
   [OOP - Bileşim (Composition)]: Cart sınıfı içinde Event ve Ticket nesnelerini barındırarak ("has-a" ilişkisi)
   daha karmaşık bir iş yapısını oluşturur. */
public class Cart
{
    private const int ReservationMinutes = 2;
    private const decimal EarlyBirdDiscountRate = 0.25m;
    private const int EarlyBirdMinimumDays = 15;

    // [OOP - Kapsülleme (Encapsulation)]: İç liste private tutulur, dışarıya yalnızca salt-okunur (IReadOnlyList)
    // olarak açılır. Böylece AddTicket/RemoveTicket metotları atlanarak sepete doğrudan müdahale edilemez.
    private readonly List<Ticket> _tickets = new();

    public Event Event { get; }
    public IReadOnlyList<Ticket> Tickets => _tickets.AsReadOnly();
    public DateTime? ExpiresAt { get; private set; }
    public int TicketCount => _tickets.Count;

    public Cart(Event eventItem)
    {
        Event = eventItem ?? throw new ArgumentNullException(nameof(eventItem), "Etkinlik bilgisi boş olamaz.");
    }

    // Sepete bilet ekler. İlk bilet eklendiğinde 2 dakikalık UTC rezervasyon süresi başlar.
    public void AddTicket(Ticket ticket)
    {
        if (ticket == null)
        {
            throw new ArgumentNullException(nameof(ticket), "Bilet bilgisi boş olamaz.");
        }

        if (ticket.Seat.EventId != Event.EventId)
        {
            throw new InvalidOperationException("Farklı bir etkinliğe ait koltuk aynı sepete eklenemez.");
        }

        if (_tickets.Any(t => t.Seat.SeatId == ticket.Seat.SeatId))
        {
            throw new InvalidOperationException("Bu koltuk zaten sepette bulunmaktadır.");
        }

        // İlk koltuk seçildiğinde 2 dakikalık süre başlar; yeni koltuk eklenmesi süreyi uzatmaz.
        if (_tickets.Count == 0)
        {
            ExpiresAt = DateTime.UtcNow.AddMinutes(ReservationMinutes);
        }

        _tickets.Add(ticket);
    }

    // Belirtilen koltuğu sepetten çıkarır. Son koltuk çıkarıldığında süre sıfırlanır.
    public bool RemoveTicket(int seatId)
    {
        var ticket = _tickets.FirstOrDefault(t => t.Seat.SeatId == seatId);
        if (ticket == null)
        {
            return false;
        }

        _tickets.Remove(ticket);

        if (_tickets.Count == 0)
        {
            ExpiresAt = null;
        }

        return true;
    }

    /// İndirim öncesi ara toplamı hesaplar.
    /// [OOP - Çok Biçimlilik (Polymorphism) Kullanımı]: t.CalculatePrice() çağrısı, biletin çalışma
    /// zamanındaki gerçek türüne göre (NormalTicket veya VipTicket) otomatik olarak doğru metodu çalıştırır.
    public decimal CalculateSubtotal()
    {
        return _tickets.Sum(t => t.CalculatePrice());
    }

    /// Etkinliğe en az 15 gün varsa %25 erken rezervasyon indirimi uygular.
    public decimal CalculateDiscount()
    {
        if (_tickets.Count == 0)
        {
            return 0m;
        }

        return _tickets.Sum(t => t.CalculatePrice() - GetFinalTicketPrice(t));
    }

    /// İndirim düşüldükten sonraki nihai toplam tutarı hesaplar.
    /// Veritabanına kaydedilecek bireysel bilet fiyatlarının toplamına birebir eşittir.
    public decimal CalculateTotal()
    {
        return _tickets.Sum(GetFinalTicketPrice);
    }

    /// Tekil bir biletin indirimli nihai fiyatını 2 ondalık basamağa yuvarlayarak döndürür.
    public decimal GetFinalTicketPrice(Ticket ticket)
    {
        if (ticket == null)
        {
            throw new ArgumentNullException(nameof(ticket));
        }

        decimal price = ticket.CalculatePrice();
        if (IsEarlyBirdEligible())
        {
            price *= (1m - EarlyBirdDiscountRate);
        }

        return Math.Round(price, 2, MidpointRounding.AwayFromZero);
    }

    public bool IsEarlyBirdEligible()
    {
        return (Event.EventDate - DateTime.Now).TotalDays >= EarlyBirdMinimumDays;
    }

    public bool IsExpired()
    {
        return ExpiresAt.HasValue && DateTime.UtcNow >= ExpiresAt.Value;
    }

    public TimeSpan GetRemainingTime()
    {
        if (!ExpiresAt.HasValue)
        {
            return TimeSpan.Zero;
        }

        TimeSpan remaining = ExpiresAt.Value - DateTime.UtcNow;
        return remaining > TimeSpan.Zero ? remaining : TimeSpan.Zero;
    }

    public void Clear()
    {
        _tickets.Clear();
        ExpiresAt = null;
    }
}
