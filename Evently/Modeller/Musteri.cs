using System.Net.Mail;

namespace Evently.Modeller;

/* Bilet satın alan müşteri bilgilerini temsil eder.
   [OOP - Tek Sorumluluk İlkesi (SRP) & Kapsülleme]: Müşteri verisiyle birlikte kendi doğrulama kuralını
   (GecerliMi) kendi içinde taşır; doğrulama mantığı formlara dağıtılmaz. */
public class Musteri
{
    public int MusteriId { get; set; }
    public string AdSoyad { get; set; } = string.Empty;
    public string Eposta { get; set; } = string.Empty;

    public Musteri()
    {
    }

    public Musteri(string adSoyad, string eposta)
    {
        AdSoyad = adSoyad?.Trim() ?? string.Empty;
        Eposta = eposta?.Trim() ?? string.Empty;
    }

    // Müşteri ad soyad ve e-posta bilgilerinin geçerli olup olmadığını doğrular.
    public bool GecerliMi()
    {
        if (string.IsNullOrWhiteSpace(AdSoyad) || AdSoyad.Trim().Length < 2)
        {
            return false;
        }

        if (string.IsNullOrWhiteSpace(Eposta))
        {
            return false;
        }

        try
        {
            var epostaAdresi = new MailAddress(Eposta.Trim());
            return epostaAdresi.Address == Eposta.Trim() && Eposta.Contains('.');
        }
        catch
        {
            return false;
        }
    }
}
