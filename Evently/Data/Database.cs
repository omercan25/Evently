using System.Text.Json;
using Microsoft.Data.SqlClient;

namespace Evently.Data;

/* Microsoft SQL Server veritabanı bağlantılarını yönetir.
   Bağlantı appsettings.local.json dosyasından okunur */
public static class Database
{
    private const string ConnectionEnvVar = "EVENTLY_CONNECTION_STRING";
    private const string LocalConfigFileName = "appsettings.local.json";

    public static SqlConnection GetConnection()
    {
        string connectionString = ResolveConnectionString();
        return new SqlConnection(connectionString);
    }

    public static bool TestConnection()
    {
        try
        {
            using var connection = GetConnection();
            connection.Open();
            return true;
        }
        catch
        {
            return false;
        }
    }

    private static string ResolveConnectionString()
    {
        string? envConnection = Environment.GetEnvironmentVariable(ConnectionEnvVar);
        if (!string.IsNullOrWhiteSpace(envConnection))
        {
            return envConnection;
        }

        string[] candidatePaths =
        {
            Path.Combine(AppContext.BaseDirectory, LocalConfigFileName),
            Path.Combine(Directory.GetCurrentDirectory(), LocalConfigFileName)
        };

        foreach (string path in candidatePaths)
        {
            if (!File.Exists(path))
            {
                continue;
            }

            string json = File.ReadAllText(path);
            using JsonDocument doc = JsonDocument.Parse(json);
            if (doc.RootElement.TryGetProperty("ConnectionStrings", out JsonElement csSection) &&
                csSection.TryGetProperty("EventlyDb", out JsonElement dbElement))
            {
                string? value = dbElement.GetString();
                if (!string.IsNullOrWhiteSpace(value))
                {
                    return value;
                }
            }
        }

        throw new InvalidOperationException(
            $"Veritabanı bağlantı dizesi bulunamadı. Lütfen '{ConnectionEnvVar}' ortam değişkenini tanımlayın veya '{LocalConfigFileName}' dosyasını oluşturun.");
    }
}
