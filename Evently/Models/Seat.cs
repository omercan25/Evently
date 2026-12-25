using Evently.Enums;

namespace Evently.Models;

/* Salon içerisindeki tekil bir koltuğu ve fiziksel konumunu temsil eder.
   Durum geçişleri encapsulation ile korunur. */
public class Seat
{
    public int SeatId { get; set; }
    public int EventId { get; set; }
    public string SeatNumber { get; set; } = string.Empty;
    public string BlockName { get; set; } = string.Empty;
    public int RowNumber { get; set; }
    public TicketType Type { get; set; }

    /* [OOP - Kapsülleme (Encapsulation)]:
       Status özelliği 'private set' ile dış dünyaya kapatılmıştır.
       Böylece koltuk durumu dışarıdan kontrolsüzce (ör. satılmış bir koltuğu tekrar boş yaparak)
       değiştirilemez; yalnızca Lock(), Release() ve Sell() metotlarındaki iş kurallarıyla güncellenir. */
    public SeatStatus Status { get; private set; } = SeatStatus.Available;

    public int PositionX { get; set; }
    public int PositionY { get; set; }
    public float RotationAngle { get; set; }

    public Seat()
    {
    }

    public bool IsAvailable()
    {
        return Status == SeatStatus.Available;
    }

    // Boş olan koltuğu geçici olarak kilitler (sepete ekleme).
    public void Lock()
    {
        if (Status == SeatStatus.Sold)
        {
            throw new InvalidOperationException("Satılmış bir koltuk seçilemez.");
        }

        if (Status == SeatStatus.Locked)
        {
            throw new InvalidOperationException("Bu koltuk zaten seçili durumda.");
        }

        Status = SeatStatus.Locked;
    }

    // Kilitli koltuğu tekrar boş duruma getirir (sepetten çıkarma veya süre dolumu).
    public void Release()
    {
        if (Status == SeatStatus.Sold)
        {
            throw new InvalidOperationException("Satılmış bir koltuk serbest bırakılamaz.");
        }

        Status = SeatStatus.Available;
    }

    // Koltuğu satılmış olarak işaretler.
    public void Sell()
    {
        if (Status == SeatStatus.Sold)
        {
            throw new InvalidOperationException("Bu koltuk zaten satılmış.");
        }

        Status = SeatStatus.Sold;
    }
}
