using System.Text.Json;
using Microsoft.Data.SqlClient;

namespace Evently.Veri;

/* Microsoft SQL Server veritabanı bağlantılarını yönetir.
   Bağlantı appsettings.local.json dosyasından okunur */
public static class Veritabani
{
    private const string YerelAyarDosyaAdi = "appsettings.local.json";

    public static SqlConnection BaglantiAl()
    {
        return new SqlConnection(BaglantiDizesiniCozumle());
    }

    private static string BaglantiDizesiniCozumle()
    {
        string ayarDosyaYolu = Path.Combine(AppContext.BaseDirectory, YerelAyarDosyaAdi);

        if (File.Exists(ayarDosyaYolu))
        {
            using JsonDocument belge = JsonDocument.Parse(File.ReadAllText(ayarDosyaYolu));
            if (belge.RootElement.TryGetProperty("ConnectionStrings", out JsonElement baglantiBolumu) &&
                baglantiBolumu.TryGetProperty("EventlyDb", out JsonElement vtElemani))
            {
                string? deger = vtElemani.GetString();
                if (!string.IsNullOrWhiteSpace(deger))
                {
                    return deger;
                }
            }
        }

        throw new InvalidOperationException(
            $"Veritabanı bağlantı dizesi bulunamadı. Lütfen '{YerelAyarDosyaAdi}' dosyasını kontrol edin.");
    }
}
