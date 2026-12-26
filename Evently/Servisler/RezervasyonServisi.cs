using System.Data;
using Evently.Modeller;
using Evently.Veri;
using Microsoft.Data.SqlClient;

namespace Evently.Servisler;

/* Müşteri kaydı, koltuk satış kontrolü ve transaction tabanlı bilet satın alma işlemlerini yönetir.
   [OOP - Tek Sorumluluk İlkesi (SRP)]: Satın alma ve veritabanı transaction yönetimi bu sınıfta izole edilmiştir. */
public class RezervasyonServisi
{
    public List<SatinAlinanBiletBilgisi> SatilanBiletleriGetir()
    {
        var biletler = new List<SatinAlinanBiletBilgisi>();
        const string sorgu = @"
            SELECT b.bilet_id, m.ad_soyad, m.eposta, e.ad AS etkinlik_adi,
                   k.koltuk_numarasi, k.bilet_turu, b.nihai_fiyat, b.satin_alma_tarihi
            FROM biletler b
            INNER JOIN musteriler m ON b.musteri_id = m.musteri_id
            INNER JOIN koltuklar k ON b.koltuk_id = k.koltuk_id
            INNER JOIN etkinlikler e ON k.etkinlik_id = e.etkinlik_id
            ORDER BY b.satin_alma_tarihi DESC, b.bilet_id DESC";

        using var baglanti = Veritabani.BaglantiAl();
        baglanti.Open();
        using var komut = new SqlCommand(sorgu, baglanti);
        using var okuyucu = komut.ExecuteReader();

        while (okuyucu.Read())
        {
            biletler.Add(new SatinAlinanBiletBilgisi
            {
                BiletId = (int)okuyucu["bilet_id"],
                MusteriAdi = (string)okuyucu["ad_soyad"],
                MusteriEposta = (string)okuyucu["eposta"],
                EtkinlikAdi = (string)okuyucu["etkinlik_adi"],
                KoltukNumarasi = (string)okuyucu["koltuk_numarasi"],
                BiletTuru = (string)okuyucu["bilet_turu"],
                NihaiFiyat = (decimal)okuyucu["nihai_fiyat"],
                SatinAlmaTarihi = (DateTime)okuyucu["satin_alma_tarihi"]
            });
        }

        return biletler;
    }

    public void BiletIptalEt(int biletId)
    {
        using var baglanti = Veritabani.BaglantiAl();
        baglanti.Open();

        const string silmeSorgusu = "DELETE FROM biletler WHERE bilet_id = @biletId";
        using var komut = new SqlCommand(silmeSorgusu, baglanti);
        komut.Parameters.AddWithValue("@biletId", biletId);

        if (komut.ExecuteNonQuery() == 0)
        {
            throw new InvalidOperationException("İptal edilecek bilet veritabanında bulunamadı.");
        }
    }

    public void BiletleriSatinAl(Musteri musteri, Sepet sepet)
    {
        using var baglanti = Veritabani.BaglantiAl();
        baglanti.Open();
        using var islem = baglanti.BeginTransaction(IsolationLevel.ReadCommitted);

        try
        {
            foreach (Bilet bilet in sepet.Biletler)
            {
                if (KoltukSatildiMi(bilet.Koltuk.KoltukId, baglanti, islem))
                {
                    throw new InvalidOperationException(
                        $"Koltuk ({bilet.Koltuk.KoltukNumarasi}) az önce başka bir kullanıcı tarafından satın alındı.");
                }
            }

            int musteriId = MusteriKaydet(musteri, baglanti, islem);
            DateTime satinAlmaTarihi = DateTime.Now;

            const string biletEklemeSorgusu = @"
                INSERT INTO biletler (musteri_id, koltuk_id, nihai_fiyat, satin_alma_tarihi)
                VALUES (@musteriId, @koltukId, @nihaiFiyat, @satinAlmaTarihi)";

            foreach (Bilet bilet in sepet.Biletler)
            {
                using var biletKomutu = new SqlCommand(biletEklemeSorgusu, baglanti, islem);
                biletKomutu.Parameters.AddWithValue("@musteriId", musteriId);
                biletKomutu.Parameters.AddWithValue("@koltukId", bilet.Koltuk.KoltukId);
                biletKomutu.Parameters.AddWithValue("@nihaiFiyat", sepet.NihaiBiletFiyatiniAl(bilet));
                biletKomutu.Parameters.AddWithValue("@satinAlmaTarihi", satinAlmaTarihi);
                biletKomutu.ExecuteNonQuery();
            }

            islem.Commit();
        }
        catch (SqlException hata) when (hata.Number == 2627 || hata.Number == 2601)
        {
            islem.Rollback();
            throw new InvalidOperationException("Seçtiğiniz koltuklardan biri az önce başka bir kullanıcı tarafından satın alındı.", hata);
        }
        catch
        {
            try
            {
                islem.Rollback();
            }
            catch
            {
                // Bağlantı kopmuşsa geri alma (rollback) hatasını yut ve asıl hatayı fırlat
            }
            throw;
        }
    }

    private static int MusteriKaydet(Musteri musteri, SqlConnection baglanti, SqlTransaction islem)
    {
        const string secimSorgusu = "SELECT TOP 1 musteri_id, ad_soyad FROM musteriler WHERE eposta = @eposta";
        using (var secimKomutu = new SqlCommand(secimSorgusu, baglanti, islem))
        {
            secimKomutu.Parameters.AddWithValue("@eposta", musteri.Eposta);
            using var okuyucu = secimKomutu.ExecuteReader();
            if (okuyucu.Read())
            {
                string mevcutAd = (string)okuyucu["ad_soyad"];
                if (!string.Equals(mevcutAd.Trim(), musteri.AdSoyad, StringComparison.OrdinalIgnoreCase))
                {
                    throw new InvalidOperationException(
                        $"Bu e-posta adresi sistemde farklı bir ad soyad ('{mevcutAd}') ile kayıtlıdır. Lütfen bilgilerinizi kontrol edin.");
                }

                return (int)okuyucu["musteri_id"];
            }
        }

        const string eklemeSorgusu = @"
            INSERT INTO musteriler (ad_soyad, eposta)
            VALUES (@adSoyad, @eposta);
            SELECT CAST(SCOPE_IDENTITY() AS INT);";
        using var eklemeKomutu = new SqlCommand(eklemeSorgusu, baglanti, islem);
        eklemeKomutu.Parameters.AddWithValue("@adSoyad", musteri.AdSoyad);
        eklemeKomutu.Parameters.AddWithValue("@eposta", musteri.Eposta);

        return (int)eklemeKomutu.ExecuteScalar()!;
    }

    private static bool KoltukSatildiMi(int koltukId, SqlConnection baglanti, SqlTransaction islem)
    {
        const string sorgu = "SELECT COUNT(1) FROM biletler WHERE koltuk_id = @koltukId";
        using var komut = new SqlCommand(sorgu, baglanti, islem);
        komut.Parameters.AddWithValue("@koltukId", koltukId);

        return (int)komut.ExecuteScalar()! > 0;
    }
}
