using System.Data;
using Evently.Modeller;
using Evently.Veri;
using Microsoft.Data.SqlClient;

namespace Evently.Servisler;

/* Müşteri kaydı, koltuk satış kontrolü ve transaction tabanlı bilet satın alma işlemlerini yönetir.
   [OOP - Tek Sorumluluk İlkesi (SRP)]: Satın alma ve veritabanı transaction yönetimi bu sınıfta izole edilmiştir. */
public class RezervasyonServisi
{
    public int MusteriKaydet(Musteri musteri, SqlConnection baglanti, SqlTransaction islem)
    {
        if (musteri == null)
        {
            throw new ArgumentNullException(nameof(musteri));
        }

        if (!musteri.GecerliMi())
        {
            throw new ArgumentException("Geçerli bir ad soyad ve e-posta adresi giriniz.");
        }

        const string secimSorgusu = "SELECT TOP 1 musteri_id, ad_soyad FROM musteriler WHERE eposta = @eposta";
        using (var secimKomutu = new SqlCommand(secimSorgusu, baglanti, islem))
        {
            secimKomutu.Parameters.AddWithValue("@eposta", musteri.Eposta.Trim());
            using var okuyucu = secimKomutu.ExecuteReader();
            if (okuyucu.Read())
            {
                int mevcutId = okuyucu.GetInt32(okuyucu.GetOrdinal("musteri_id"));
                string mevcutAd = okuyucu.GetString(okuyucu.GetOrdinal("ad_soyad"));

                if (!string.Equals(mevcutAd.Trim(), musteri.AdSoyad.Trim(), StringComparison.OrdinalIgnoreCase))
                {
                    throw new InvalidOperationException(
                        $"Bu e-posta adresi sistemde farklı bir ad soyad ('{mevcutAd}') ile kayıtlıdır. Lütfen bilgilerinizi kontrol edin.");
                }

                musteri.MusteriId = mevcutId;
                return mevcutId;
            }
        }

        const string eklemeSorgusu = @"
            INSERT INTO musteriler (ad_soyad, eposta)
            VALUES (@adSoyad, @eposta);
            SELECT CAST(SCOPE_IDENTITY() AS INT);";
        using var eklemeKomutu = new SqlCommand(eklemeSorgusu, baglanti, islem);
        eklemeKomutu.Parameters.AddWithValue("@adSoyad", musteri.AdSoyad.Trim());
        eklemeKomutu.Parameters.AddWithValue("@eposta", musteri.Eposta.Trim());

        int yeniId = Convert.ToInt32(eklemeKomutu.ExecuteScalar());
        musteri.MusteriId = yeniId;
        return yeniId;
    }

    public bool KoltukSatildiMi(int koltukId, SqlConnection baglanti, SqlTransaction islem)
    {
        const string sorgu = "SELECT COUNT(1) FROM biletler WHERE koltuk_id = @koltukId";
        using var komut = new SqlCommand(sorgu, baglanti, islem);
        komut.Parameters.AddWithValue("@koltukId", koltukId);

        int adet = Convert.ToInt32(komut.ExecuteScalar());
        return adet > 0;
    }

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
                BiletId = okuyucu.GetInt32(okuyucu.GetOrdinal("bilet_id")),
                MusteriAdi = okuyucu.GetString(okuyucu.GetOrdinal("ad_soyad")),
                MusteriEposta = okuyucu.GetString(okuyucu.GetOrdinal("eposta")),
                EtkinlikAdi = okuyucu.GetString(okuyucu.GetOrdinal("etkinlik_adi")),
                KoltukNumarasi = okuyucu.GetString(okuyucu.GetOrdinal("koltuk_numarasi")),
                BiletTuru = okuyucu.GetString(okuyucu.GetOrdinal("bilet_turu")),
                NihaiFiyat = okuyucu.GetDecimal(okuyucu.GetOrdinal("nihai_fiyat")),
                SatinAlmaTarihi = okuyucu.GetDateTime(okuyucu.GetOrdinal("satin_alma_tarihi"))
            });
        }

        return biletler;
    }

    public bool BiletIptalEt(int biletId)
    {
        if (biletId <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(biletId), "Geçersiz bilet numarası.");
        }

        using var baglanti = Veritabani.BaglantiAl();
        baglanti.Open();
        using var islem = baglanti.BeginTransaction(IsolationLevel.ReadCommitted);

        try
        {
            const string silmeSorgusu = "DELETE FROM biletler WHERE bilet_id = @biletId";
            using var komut = new SqlCommand(silmeSorgusu, baglanti, islem);
            komut.Parameters.AddWithValue("@biletId", biletId);

            int etkilenenSatirSayisi = komut.ExecuteNonQuery();
            if (etkilenenSatirSayisi == 0)
            {
                throw new InvalidOperationException("İptal edilecek bilet veritabanında bulunamadı.");
            }

            islem.Commit();
            return true;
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

    public bool BiletleriSatinAl(Musteri musteri, Sepet sepet)
    {
        if (musteri == null)
        {
            throw new ArgumentNullException(nameof(musteri));
        }

        if (sepet == null)
        {
            throw new ArgumentNullException(nameof(sepet));
        }

        if (!musteri.GecerliMi())
        {
            throw new ArgumentException("Lütfen geçerli bir ad soyad ve e-posta adresi giriniz.");
        }

        if (sepet.BiletSayisi == 0)
        {
            throw new InvalidOperationException("Sepetinizde seçili koltuk bulunmamaktadır.");
        }

        if (sepet.SuresiDolduMu())
        {
            throw new InvalidOperationException("Rezervasyon süreniz dolmuştur. Lütfen koltukları yeniden seçiniz.");
        }

        if (!sepet.Etkinlik.GelecekteMi())
        {
            throw new InvalidOperationException("Geçmiş bir etkinlik için bilet satın alınamaz.");
        }

        using var baglanti = Veritabani.BaglantiAl();
        baglanti.Open();
        using var islem = baglanti.BeginTransaction(IsolationLevel.ReadCommitted);

        try
        {
            const string etkinlikSorgusu = "SELECT TOP 1 etkinlik_tarihi FROM etkinlikler WHERE etkinlik_id = @etkinlikId";
            using (var etkinlikKomutu = new SqlCommand(etkinlikSorgusu, baglanti, islem))
            {
                etkinlikKomutu.Parameters.AddWithValue("@etkinlikId", sepet.Etkinlik.EtkinlikId);
                object? sonuc = etkinlikKomutu.ExecuteScalar();
                if (sonuc == null)
                {
                    throw new InvalidOperationException("Seçilen etkinlik veritabanında bulunamadı.");
                }

                DateTime vtEtkinlikTarihi = Convert.ToDateTime(sonuc);
                if (vtEtkinlikTarihi <= DateTime.Now)
                {
                    throw new InvalidOperationException("Etkinlik tarihi geçtiği için satın alma yapılamaz.");
                }
            }

            const string koltukSahipSorgusu = "SELECT COUNT(1) FROM koltuklar WHERE koltuk_id = @koltukId AND etkinlik_id = @etkinlikId";
            foreach (Bilet bilet in sepet.Biletler)
            {
                using (var sahipKomutu = new SqlCommand(koltukSahipSorgusu, baglanti, islem))
                {
                    sahipKomutu.Parameters.AddWithValue("@koltukId", bilet.Koltuk.KoltukId);
                    sahipKomutu.Parameters.AddWithValue("@etkinlikId", sepet.Etkinlik.EtkinlikId);
                    if (Convert.ToInt32(sahipKomutu.ExecuteScalar()) == 0)
                    {
                        throw new InvalidOperationException($"Koltuk ({bilet.Koltuk.KoltukNumarasi}) bu etkinliğe ait değil.");
                    }
                }

                if (KoltukSatildiMi(bilet.Koltuk.KoltukId, baglanti, islem))
                {
                    throw new InvalidOperationException(
                        $"Koltuk ({bilet.Koltuk.KoltukNumarasi}) az önce başka bir kullanıcı tarafından satın alındı.");
                }
            }

            int musteriId = MusteriKaydet(musteri, baglanti, islem);

            if (sepet.SuresiDolduMu())
            {
                throw new InvalidOperationException("İşlem sırasında rezervasyon süreniz doldu.");
            }

            DateTime satinAlmaTarihi = DateTime.Now;
            const string biletEklemeSorgusu = @"
                INSERT INTO biletler (musteri_id, koltuk_id, nihai_fiyat, satin_alma_tarihi)
                VALUES (@musteriId, @koltukId, @nihaiFiyat, @satinAlmaTarihi)";

            foreach (Bilet bilet in sepet.Biletler)
            {
                decimal nihaiFiyat = sepet.NihaiBiletFiyatiniAl(bilet);
                if (nihaiFiyat <= 0)
                {
                    throw new ArgumentOutOfRangeException(nameof(nihaiFiyat), "Bilet fiyatı sıfırdan büyük olmalıdır.");
                }

                using var biletKomutu = new SqlCommand(biletEklemeSorgusu, baglanti, islem);
                biletKomutu.Parameters.AddWithValue("@musteriId", musteriId);
                biletKomutu.Parameters.AddWithValue("@koltukId", bilet.Koltuk.KoltukId);
                biletKomutu.Parameters.AddWithValue("@nihaiFiyat", nihaiFiyat);
                biletKomutu.Parameters.AddWithValue("@satinAlmaTarihi", satinAlmaTarihi);
                biletKomutu.ExecuteNonQuery();
            }

            islem.Commit();
            return true;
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
}
