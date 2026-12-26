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
    public List<Etkinlik> EtkinlikleriGetir()
    {
        var etkinlikler = new List<Etkinlik>();
        const string sorgu = @"
            SELECT etkinlik_id, ad, kategori, etkinlik_tarihi, mekan, salon,
                   temel_fiyat, sahne_konumu, harita_genisligi, harita_yuksekligi
            FROM etkinlikler
            ORDER BY etkinlik_tarihi ASC";

        using var baglanti = Veritabani.BaglantiAl();
        baglanti.Open();
        using var komut = new SqlCommand(sorgu, baglanti);
        using var okuyucu = komut.ExecuteReader();

        while (okuyucu.Read())
        {
            etkinlikler.Add(new Etkinlik
            {
                EtkinlikId = (int)okuyucu["etkinlik_id"],
                Ad = (string)okuyucu["ad"],
                Kategori = (string)okuyucu["kategori"],
                EtkinlikTarihi = (DateTime)okuyucu["etkinlik_tarihi"],
                Mekan = (string)okuyucu["mekan"],
                Salon = (string)okuyucu["salon"],
                TemelFiyat = (decimal)okuyucu["temel_fiyat"],
                SahneKonumu = (string)okuyucu["sahne_konumu"],
                HaritaGenisligi = (int)okuyucu["harita_genisligi"],
                HaritaYuksekligi = (int)okuyucu["harita_yuksekligi"]
            });
        }

        return etkinlikler;
    }

    public List<Koltuk> KoltuklariGetir(int etkinlikId)
    {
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
                KoltukId = (int)okuyucu["koltuk_id"],
                EtkinlikId = (int)okuyucu["etkinlik_id"],
                KoltukNumarasi = (string)okuyucu["koltuk_numarasi"],
                BlokAdi = (string)okuyucu["blok_adi"],
                SiraNumarasi = (int)okuyucu["sira_numarasi"],
                Tur = Enum.Parse<BiletTuru>((string)okuyucu["bilet_turu"], ignoreCase: true),
                KonumX = (int)okuyucu["konum_x"],
                KonumY = (int)okuyucu["konum_y"],
                DonusAcisi = (float)okuyucu["donus_acisi"]
            };

            if ((int)okuyucu["satildi_mi"] == 1)
            {
                koltuk.Sat();
            }

            koltuklar.Add(koltuk);
        }

        return koltuklar;
    }
}
