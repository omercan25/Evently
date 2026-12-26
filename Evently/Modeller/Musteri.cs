using System.Net.Mail;

namespace Evently.Modeller;

/* Bilet satın alan müşteri bilgilerini temsil eder.
   [OOP - Tek Sorumluluk İlkesi (SRP) & Kapsülleme]: Müşteri verisiyle birlikte kendi doğrulama kuralını
   (GecerliMi) kendi içinde taşır; doğrulama mantığı formlara dağıtılmaz. */
public class Musteri
{
    public string AdSoyad { get; }
    public string Eposta { get; }

    public Musteri(string adSoyad, string eposta)
    {
        AdSoyad = adSoyad?.Trim() ?? string.Empty;
        Eposta = eposta?.Trim() ?? string.Empty;
    }

    // Müşteri ad soyad ve e-posta bilgilerinin geçerli olup olmadığını doğrular.
    public bool GecerliMi()
    {
        if (AdSoyad.Length < 2 || string.IsNullOrWhiteSpace(Eposta))
        {
            return false;
        }

        try
        {
            var epostaAdresi = new MailAddress(Eposta);
            return epostaAdresi.Address == Eposta && Eposta.Contains('.');
        }
        catch
        {
            return false;
        }
    }
}
