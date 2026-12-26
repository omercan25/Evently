using System.Text.Json;
using Microsoft.Data.SqlClient;

namespace Evently.Veri;

/* Microsoft SQL Server veritabanı bağlantılarını yönetir.
   Bağlantı appsettings.local.json dosyasından okunur */
public static class Veritabani
{
    private const string BaglantiOrtamDegiskeni = "EVENTLY_CONNECTION_STRING";
    private const string YerelAyarDosyaAdi = "appsettings.local.json";

    public static SqlConnection BaglantiAl()
    {
        string baglantiDizesi = BaglantiDizesiniCozumle();
        return new SqlConnection(baglantiDizesi);
    }

    public static bool BaglantiyiTestEt()
    {
        try
        {
            using var baglanti = BaglantiAl();
            baglanti.Open();
            return true;
        }
        catch
        {
            return false;
        }
    }

    private static string BaglantiDizesiniCozumle()
    {
        string? ortamBaglantisi = Environment.GetEnvironmentVariable(BaglantiOrtamDegiskeni);
        if (!string.IsNullOrWhiteSpace(ortamBaglantisi))
        {
            return ortamBaglantisi;
        }

        string[] adayYollar =
        {
            Path.Combine(AppContext.BaseDirectory, YerelAyarDosyaAdi),
            Path.Combine(Directory.GetCurrentDirectory(), YerelAyarDosyaAdi)
        };

        foreach (string yol in adayYollar)
        {
            if (!File.Exists(yol))
            {
                continue;
            }

            string jsonMetni = File.ReadAllText(yol);
            using JsonDocument belge = JsonDocument.Parse(jsonMetni);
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
            $"Veritabanı bağlantı dizesi bulunamadı. Lütfen '{BaglantiOrtamDegiskeni}' ortam değişkenini tanımlayın veya '{YerelAyarDosyaAdi}' dosyasını oluşturun.");
    }
}
