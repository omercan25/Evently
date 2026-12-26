namespace Evently.Modeller;

/* Normal koltuklar için bilet sınıfı (Temel fiyat x 1).
   [OOP - Kalıtım (Inheritance)]: Bilet soyut sınıfından miras alır ve Koltuk, TemelFiyat özelliklerini devralır. */
public class NormalBilet : Bilet
{
    public NormalBilet(Koltuk koltuk, decimal temelFiyat) : base(koltuk, temelFiyat)
    {
    }

    /* [OOP - Çok Biçimlilik (Polymorphism)]: Bilet sınıfındaki soyut FiyatHesapla() metodunu
       Normal bilet kuralına (Temel fiyat x 1) göre override eder. */
    public override decimal FiyatHesapla()
    {
        return Math.Round(TemelFiyat * 1m, 2, MidpointRounding.AwayFromZero);
    }
}
