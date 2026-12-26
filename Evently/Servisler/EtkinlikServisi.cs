using Evently.Enumlar;
using Evently.Modeller;
using Evently.Veri;
using Microsoft.Data.SqlClient;

namespace Evently.Servisler;

/* Etkinlik ve koltuk bilgilerinin Microsoft SQL Server veritabanından okunmasını sağlar.
   [OOP - Tek Sorumluluk İlkesi (SRP)]: SQL sorguları ve veritabanı okuma işlemleri arayüzden (Formlar)
   tamamen ayrılarak bu servis sınıfında toplanmıştır. */
public class EtkinlikServisi
{
    private const string TemelEtkinlikSecimSorgusu = @"
        SELECT e.etkinlik_id, e.ad, e.kategori, e.etkinlik_tarihi, e.mekan, e.salon,
               e.temel_fiyat, e.sahne_konumu, e.harita_genisligi, e.harita_yuksekligi,
               COUNT(k.koltuk_id) AS kapasite
        FROM etkinlikler e
        LEFT JOIN koltuklar k ON e.etkinlik_id = k.etkinlik_id";

    private const string EtkinlikGruplamaSorgusu = @"
        GROUP BY e.etkinlik_id, e.ad, e.kategori, e.etkinlik_tarihi, e.mekan, e.salon,
                 e.temel_fiyat, e.sahne_konumu, e.harita_genisligi, e.harita_yuksekligi";

    public List<Etkinlik> EtkinlikleriGetir()
    {
        var etkinlikler = new List<Etkinlik>();
        string sorgu = $"{TemelEtkinlikSecimSorgusu} {EtkinlikGruplamaSorgusu} ORDER BY e.etkinlik_tarihi ASC";

        using var baglanti = Veritabani.BaglantiAl();
        baglanti.Open();
        using var komut = new SqlCommand(sorgu, baglanti);
        using var okuyucu = komut.ExecuteReader();

        while (okuyucu.Read())
        {
            etkinlikler.Add(EtkinlikEsle(okuyucu));
        }

        return etkinlikler;
    }

    public Etkinlik? IdIleEtkinlikGetir(int etkinlikId)
    {
        if (etkinlikId <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(etkinlikId), "Etkinlik ID sıfırdan büyük olmalıdır.");
        }

        string sorgu = $"{TemelEtkinlikSecimSorgusu} WHERE e.etkinlik_id = @etkinlikId {EtkinlikGruplamaSorgusu}";

        using var baglanti = Veritabani.BaglantiAl();
        baglanti.Open();
        using var komut = new SqlCommand(sorgu, baglanti);
        komut.Parameters.AddWithValue("@etkinlikId", etkinlikId);

        using var okuyucu = komut.ExecuteReader();
        return okuyucu.Read() ? EtkinlikEsle(okuyucu) : null;
    }

    public List<Koltuk> KoltuklariGetir(int etkinlikId)
    {
        if (etkinlikId <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(etkinlikId), "Etkinlik ID sıfırdan büyük olmalıdır.");
        }

        var koltuklar = new List<Koltuk>();
        const string sorgu = @"
            SELECT k.koltuk_id, k.etkinlik_id, k.koltuk_numarasi, k.blok_adi, k.sira_numarasi,
                   k.bilet_turu, k.konum_x, k.konum_y, k.donus_acisi,
                   CASE WHEN b.bilet_id IS NOT NULL THEN 1 ELSE 0 END AS satildi_mi
            FROM koltuklar k
            LEFT JOIN biletler b ON k.koltuk_id = b.koltuk_id
            WHERE k.etkinlik_id = @etkinlikId
            ORDER BY k.sira_numarasi ASC, k.koltuk_id ASC";

        using var baglanti = Veritabani.BaglantiAl();
        baglanti.Open();
        using var komut = new SqlCommand(sorgu, baglanti);
        komut.Parameters.AddWithValue("@etkinlikId", etkinlikId);

        using var okuyucu = komut.ExecuteReader();
        while (okuyucu.Read())
        {
            var koltuk = new Koltuk
            {
                KoltukId = okuyucu.GetInt32(okuyucu.GetOrdinal("koltuk_id")),
                EtkinlikId = okuyucu.GetInt32(okuyucu.GetOrdinal("etkinlik_id")),
                KoltukNumarasi = okuyucu.GetString(okuyucu.GetOrdinal("koltuk_numarasi")),
                BlokAdi = okuyucu.GetString(okuyucu.GetOrdinal("blok_adi")),
                SiraNumarasi = okuyucu.GetInt32(okuyucu.GetOrdinal("sira_numarasi")),
                Tur = Enum.Parse<BiletTuru>(okuyucu.GetString(okuyucu.GetOrdinal("bilet_turu")), ignoreCase: true),
                KonumX = okuyucu.GetInt32(okuyucu.GetOrdinal("konum_x")),
                KonumY = okuyucu.GetInt32(okuyucu.GetOrdinal("konum_y")),
                DonusAcisi = okuyucu.GetFloat(okuyucu.GetOrdinal("donus_acisi"))
            };

            if (okuyucu.GetInt32(okuyucu.GetOrdinal("satildi_mi")) == 1)
            {
                koltuk.Sat();
            }

            koltuklar.Add(koltuk);
        }

        return koltuklar;
    }

    private static Etkinlik EtkinlikEsle(SqlDataReader okuyucu)
    {
        return new Etkinlik
        {
            EtkinlikId = okuyucu.GetInt32(okuyucu.GetOrdinal("etkinlik_id")),
            Ad = okuyucu.GetString(okuyucu.GetOrdinal("ad")),
            Kategori = okuyucu.GetString(okuyucu.GetOrdinal("kategori")),
            EtkinlikTarihi = okuyucu.GetDateTime(okuyucu.GetOrdinal("etkinlik_tarihi")),
            Mekan = okuyucu.GetString(okuyucu.GetOrdinal("mekan")),
            Salon = okuyucu.GetString(okuyucu.GetOrdinal("salon")),
            TemelFiyat = okuyucu.GetDecimal(okuyucu.GetOrdinal("temel_fiyat")),
            SahneKonumu = okuyucu.GetString(okuyucu.GetOrdinal("sahne_konumu")),
            HaritaGenisligi = okuyucu.GetInt32(okuyucu.GetOrdinal("harita_genisligi")),
            HaritaYuksekligi = okuyucu.GetInt32(okuyucu.GetOrdinal("harita_yuksekligi")),
            Kapasite = okuyucu.GetInt32(okuyucu.GetOrdinal("kapasite"))
        };
    }
}
