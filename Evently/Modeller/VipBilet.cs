namespace Evently.Modeller;

/* VIP koltuklar için bilet sınıfı (Temel fiyat x 2).
   [OOP - Kalıtım (Inheritance)]: Bilet soyut sınıfından türetilmiştir. */
public class VipBilet : Bilet
{
    public VipBilet(Koltuk koltuk, decimal temelFiyat) : base(koltuk, temelFiyat)
    {
    }

    /* [OOP - Çok Biçimlilik (Polymorphism)]: Bilet sınıfındaki FiyatHesapla() metodunu
       VIP bilet kuralına (Temel fiyat x 2) göre override eder. Sepet hesaplamasında aynı Bilet
       referansı üzerinden farklı fiyatlar bu sayede elde edilir. */
    public override decimal FiyatHesapla()
    {
        return Math.Round(TemelFiyat * 2m, 2, MidpointRounding.AwayFromZero);
    }
}
