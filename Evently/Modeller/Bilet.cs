namespace Evently.Modeller;

/* Tüm bilet türleri için soyut (abstract) temel sınıf.
   [OOP - Soyutlama (Abstraction)]: Bu sınıf doğrudan 'new Bilet(...)' şeklinde örneklenemez.
   Yalnızca alt sınıflar (NormalBilet, VipBilet) için ortak şablonu ve zorunlu sözleşmeyi tanımlar.
   [OOP - Kapsülleme (Encapsulation)]: Koltuk ve TemelFiyat yalnızca okunabilir (get) olarak tanımlanmıştır;
   nesne oluşturulduktan sonra dışarıdan değiştirilemez. */
public abstract class Bilet
{
    public Koltuk Koltuk { get; }
    public decimal TemelFiyat { get; }

    // Protected yapıcı metot: Yalnızca bu sınıftan kalıtım alan alt sınıflar tarafından çağrılabilir.
    protected Bilet(Koltuk koltuk, decimal temelFiyat)
    {
        Koltuk = koltuk ?? throw new ArgumentNullException(nameof(koltuk), "Koltuk bilgisi boş olamaz.");

        if (temelFiyat <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(temelFiyat), "Temel fiyat sıfırdan büyük olmalıdır.");
        }

        TemelFiyat = temelFiyat;
    }

    /* [OOP - Çok Biçimlilik (Polymorphism) & Soyutlama (Abstraction)]:
       Gövdesi olmayan soyut metottur. Her alt sınıf kendi bilet türüne göre fiyat hesaplama
       kuralını bu metodu override ederek (ezerek) uygulamak zorundadır. */
    public abstract decimal FiyatHesapla();
}
