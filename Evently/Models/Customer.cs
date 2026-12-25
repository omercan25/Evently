using System.Net.Mail;

namespace Evently.Models;

/* Bilet satın alan müşteri bilgilerini temsil eder.
   [OOP - Tek Sorumluluk İlkesi (SRP) & Kapsülleme]: Müşteri verisiyle birlikte kendi doğrulama kuralını
   (IsValid) kendi içinde taşır; doğrulama mantığı formlara dağıtılmaz. */
public class Customer
{
    public int CustomerId { get; set; }
    public string FullName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;

    public Customer()
    {
    }

    public Customer(string fullName, string email)
    {
        FullName = fullName?.Trim() ?? string.Empty;
        Email = email?.Trim() ?? string.Empty;
    }

    // Müşteri ad soyad ve e-posta bilgilerinin geçerli olup olmadığını doğrular.
    public bool IsValid()
    {
        if (string.IsNullOrWhiteSpace(FullName) || FullName.Trim().Length < 2)
        {
            return false;
        }

        if (string.IsNullOrWhiteSpace(Email))
        {
            return false;
        }

        try
        {
            var address = new MailAddress(Email.Trim());
            return address.Address == Email.Trim() && Email.Contains('.');
        }
        catch
        {
            return false;
        }
    }
}
