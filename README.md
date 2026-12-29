# Evently - Etkinlik, Dinamik Salon Oturma Planı ve Biletleme Sistemi

## Proje Hakkında
**Evently**, Nesne Tabanlı Programlama (OOP) prensipleri temel alınarak **C# (.NET 10 Windows Forms)** ve **Microsoft SQL Server (MSSQL)** ile geliştirilmiş masaüstü etkinlik biletleme uygulamasıdır.

Uygulama; kullanıcıların güncel etkinlikleri kart tabanlı arayüz üzerinden incelemesini, her etkinliğin salon mimarisine göre **GDI+ ile dinamik olarak çizilen oturma planı** üzerinden koltuk seçmesini, **VIP / Normal** bilet katsayıları ve **erken rezervasyon indirimi** ile anlık fiyat hesaplamasını, **2 dakikalık geçici sepet kilidi** eşliğinde bilet satın almasını ve satılan biletlerin yönetilip iptal edilebilmesini sağlar.

---

## Kullanılan Teknolojiler
- **Programlama Dili & Platform:** C# (.NET 10, `net10.0-windows`, `PerMonitorV2` High-DPI desteği)
- **Kullanıcı Arayüzü:** Windows Forms (WinForms) ve özel GDI+ çizim bileşeni (`System.Drawing`, `System.Drawing.Drawing2D`)
- **Veritabanı:** Microsoft SQL Server (`evently_db`)
- **Veri Erişimi:** `Microsoft.Data.SqlClient` (Parametreli T-SQL sorguları ve `SqlTransaction` yönetimi)
- **Yapılandırma:** `System.Text.Json` ile `appsettings.local.json` üzerinden yerel bağlantı dizesi okuma

---

## Proje Klasör ve Katman Yapısı

```text
Evently/
├── Enumlar/
│   ├── BiletTuru.cs                  # Normal ve VIP bilet türleri
│   └── KoltukDurumu.cs               # Bos, Kilitli ve Satildi koltuk durumları
├── Modeller/
│   ├── Bilet.cs                      # Soyut (abstract) temel bilet sınıfı
│   ├── NormalBilet.cs                # Normal bilet fiyatlandırması (1x)
│   ├── VipBilet.cs                   # VIP bilet fiyatlandırması (2x)
│   ├── Etkinlik.cs                   # Etkinlik bilgileri, harita boyutları ve tarih kontrolü
│   ├── Koltuk.cs                     # Koltuk konumu, açısı ve kapsüllenmiş durum geçişleri
│   ├── Musteri.cs                    # Müşteri modeli ve ad-soyad / e-posta doğrulaması
│   ├── Sepet.cs                      # Sepet, indirim hesaplama ve 2 dk rezervasyon sayacı
│   └── SatinAlinanBiletBilgisi.cs    # Satılan biletler listesi için özet veri modeli
├── Veri/
│   └── Veritabani.cs                 # appsettings.local.json üzerinden SqlConnection üretimi
├── Servisler/
│   ├── EtkinlikServisi.cs            # Etkinlik ve koltuk durumlarını veritabanından okuma
│   └── RezervasyonServisi.cs         # Transaction tabanlı bilet satışı, müşteri kaydı ve iptal
├── Kontroller/
│   └── KoltukHaritasiKontrolu.cs     # GDI+ tabanlı dinamik salon haritası UserControl bileşeni
├── Formlar/
│   ├── AnaForm.cs                    # Etkinlik kartları ve satılan bilet yönetimi ekranı
│   └── RezervasyonFormu.cs           # Salon haritası, sepet özeti, geri sayım ve satın alma ekranı
└── Images/                           # Etkinlik afişleri ve uygulama logoları

Veritabani/
├── sema.sql                          # Veritabanı tabloları, kısıtlar (CHECK, UNIQUE, FK)
└── veri.sql                          # 6 örnek etkinlik ve salon koltuk koordinat verileri
```

---

## Salon Haritası Nasıl Oluşturuldu? (GDI+ ve Veritabanı Tabanlı Çizim Mimarisi)

Projede salon oturma planları için sabit görseller veya yüzlerce standart WinForms `Button` kontrolü **kullanılmamıştır**. Standart kontrollerle eğrisel/açılı salon düzenleri oluşturmak hem performans hem de döndürme desteği açısından yetersiz olduğundan, `KoltukHaritasiKontrolu` (`UserControl`) sınıfı içinde **veritabanı güdümlü vektörel GDI+ çizim motoru** geliştirilmiştir.

### 1. Veritabanı Tabanlı Sanal Koordinat Sistemi
Her salonun geometrisi koda gömülmek yerine veritabanında tanımlanır:
- **`etkinlikler` tablosu:** Etkinliğe ait sanal çizim tuvalinin genişliğini (`harita_genisligi`), yüksekliğini (`harita_yuksekligi`) ve sahnenin yerini (`sahne_konumu`: `'Ust'` veya `'Alt'`) belirler.
- **`koltuklar` tablosu:** Her koltuğun sanal tuval üzerindeki merkez koordinatlarını (`konum_x`, `konum_y`), sahneye bakış açısını (`donus_acisi` - derece cinsinden), blok/sıra bilgisini ve türünü (`VIP` / `Normal`) tutar.

Bu yapı sayesinde tek bir çizim kontrolüyle `Veritabani/veri.sql` üzerinde **4 farklı salon mimarisine sahip 6 etkinlik** modellenmiştir:

| Etkinlik | Salon Tipi | Tuval Boyutu | Sahne | Geometri ve Açı Yapısı |
| :--- | :--- | :---: | :---: | :--- |
| **Rammstein** | Tiyatro (Düz) | `800 x 600` | Üst | A ve B düz bloklar, `0°` sabit açı (60 koltuk) |
| **Hamlet** | Tiyatro (Açılı Kanat) | `800 x 600` | Üst | Orta blok `0°`, sol/sağ kanat bloklar sahneye dönük `±10°` açılı (48 koltuk) |
| **Tech'27 : AI Age** | Yarım Daire (Amfi) | `860 x 600` | Alt | Eş merkezli yaylar üzerinde `-65.6°` ile `+65.6°` arası kademeli açı (36 koltuk) |
| **Caz Gecesi** | Yelpaze | `900 x 640` | Üst | 5 yay sırası halinde `+60.9°` ile `-60.9°` arası yelpaze dizilimi (60 koltuk) |
| **Aleksandrov Korosu** | Yelpaze (Geniş Opera) | `960 x 680` | Üst | 4 blok ve 6 yay sırası, `+66.5°` ile `-66.5°` arası geniş kavisli dizilim (80 koltuk) |
| **Tolgshow** | Açılı Salon | `820 x 580` | Üst | Ön VIP sırası düz (`0°`), arka yan bloklar sahneye dönük `±12°` açılı (38 koltuk) |

### 2. En-Boy Oranını Koruyan Dinamik Ölçekleme (`DonusumuHesapla`)
Pencere boyutu değiştiğinde veya farklı çözünürlüklü ekranlarda haritanın deforme olmaması için `20 px` kenar boşluğu (`KenarBoslugu`) bırakılarak ölçek ve merkezleme ofseti hesaplanır:

```text
olcek     = min(uygunGenislik / HaritaGenisligi, uygunYukseklik / HaritaYuksekligi)
kaydirmaX = (KontrolGenisligi - HaritaGenisligi * olcek) / 2
kaydirmaY = (KontrolYuksekligi - HaritaYuksekligi * olcek) / 2
```

`OnPaint` sırasında `Graphics.TranslateTransform(kaydirmaX, kaydirmaY)` ve `Graphics.ScaleTransform(olcek, olcek)` uygulanarak tüm sanal koordinatlar ekrana orantılı biçimde aktarılır.

### 3. GDI+ ile Sahne ve Döndürülmüş Koltuk Çizimi (`OnPaint`)
- **Titremesiz ve Pürüzsüz Çizim:** Kontrol yapıcısında `DoubleBuffered = true` ve `ResizeRedraw = true` etkinleştirilmiş; çizimde `SmoothingMode.AntiAlias` ve `TextRenderingHint.ClearTypeGridFit` kullanılmıştır.
- **Sahne Çizimi (`SahneyiCiz`):** Sanal harita genişliğinin `%56`'sı genişliğinde yuvarlatılmış dikdörtgen (`GraphicsPath`) oluşturulur ve `SahneKonumu` değerine göre tuvalin üstüne veya altına `"SAHNE"` etiketiyle çizilir.
- **Koltuk Çizimi (`KoltuklariCiz`):** Her koltuk (`34x28 px`, `5 px` köşe yarıçaplı) kendi merkezi etrafında döndürülerek çizilir:
  1. `grafik.Save()` ile mevcut dönüşüm matrisi kaydedilir.
  2. `TranslateTransform(koltuk.KonumX, koltuk.KonumY)` ile koltuğun merkezine gidilir.
  3. `RotateTransform(koltuk.DonusAcisi)` ile koltuk sahneye bakacak şekilde döndürülür.
  4. Koltuk gövdesi ve numarası merkez etrafında `(-17, -14, 34, 28)` dikdörtgenine çizilir, ardından `grafik.Restore()` ile matris sıfırlanır.
- **Renk Kodları ve Hover Efekti:**
  - **Boş VIP:** Altın Sarısı (`RGB: 242, 183, 5`)
  - **Boş Normal:** Mavi (`RGB: 43, 108, 176`)
  - **Seçilen (Geçici Kilitli):** Yeşil (`RGB: 47, 133, 90`)
  - **Satılmış:** Gri (`RGB: 160, 174, 192`)
  - Fare seçilebilir bir koltuğun üzerine geldiğinde kenar çizgisi kalınlaşır ve imleç el (`Cursors.Hand`) simgesine dönüşür.

### 4. Döndürülmüş Koltuklarda Hassas Tıklama Algılama (`NoktadakiKoltuguBul`)
Koltuklar farklı açılarla döndürüldüğü için standart dikdörtgen sınır kontrolü (`Rectangle.Contains`) doğru sonuç vermez. Bu nedenle ters dönüşüm matematiği (hit-testing) uygulanmıştır:
1. Farenin ekran koordinatı `(nokta.X, nokta.Y)`, mevcut `kaydirma` ve `olcek` değerleriyle önce sanal harita koordinatına `(haritaX, haritaY)` dönüştürülür.
2. Koltuk merkezine olan uzaklık vektörü `(farkX, farkY)` hesaplanır.
3. Bu vektöre **`-DonusAcisi` (`radyan`) açısıyla 2 boyutlu ters rotasyon matrisi** uygulanarak farenin koltuğun kendi yerel eksenindeki konumu bulunur:
   ```text
   yerelX = farkX * cos(radyan) - farkY * sin(radyan)
   yerelY = farkX * sin(radyan) + farkY * cos(radyan)
   ```
4. `|yerelX| <= KoltukGenisligi / 2` (`17 px`) ve `|yerelY| <= KoltukYuksekligi / 2` (`14 px`) koşulları sağlanıyorsa, tıklanan veya üzerine gelinen açılı koltuk piksel hassasiyetiyle tespit edilir.

---

## İş Kuralları ve Uygulama Özellikleri

- **Etkinlik Seçimi ve Tarih Kontrolü (`AnaForm`):** Etkinlikler veritabanından okunarak kartlar üzerinde kategori, tarih, mekân ve başlangıç fiyatıyla gösterilir. Tarihi geçmiş etkinlikler `Etkinlik.GelecekteMi()` kontrolüyle satışa kapatılır.
- **Dinamik Fiyatlandırma:**
  - **Normal Bilet (`NormalBilet`):** `Temel Fiyat x 1`
  - **VIP Bilet (`VipBilet`):** `Temel Fiyat x 2`
  - **Erken Rezervasyon İndirimi:** Etkinlik tarihine **15 gün veya daha fazla** süre varsa sepetteki biletlere otomatik **%25 indirim** uygulanır.
- **2 Dakikalık Geçici Koltuk Rezervasyonu (`Sepet`):**
  - Sepete ilk koltuk eklendiğinde `DateTime.UtcNow` tabanlı **2 dakikalık** geri sayım başlar (sonradan koltuk eklemek süreyi uzatmaz, sepet tamamen boşaltılırsa süre sıfırlanır).
  - Süre dolduğunda seçili koltuklar otomatik olarak serbest bırakılır ve form temizlenir.
- **Transaction Tabanlı Güvenli Satın Alma (`RezervasyonServisi`):**
  - Müşteri ad-soyad ve e-posta formatı `Musteri.GecerliMi()` ile doğrulanır; aynı e-posta sistemde farklı bir isimle kayıtlıysa veri tutarlılığı için işlem reddedilir.
  - Satın alma işlemi `SqlTransaction` (`IsolationLevel.ReadCommitted`) içinde gerçekleştirilir. Hem ön sorgu kontrolü hem de veritabanındaki `UNIQUE (koltuk_id)` kısıtı (`SqlException 2627 / 2601`) ile aynı koltuğun mükerrer satışı engellenir.
- **Satılan Biletleri Listeleme ve İptal Etme:** `AnaForm` üzerindeki **Satılan Biletler** sekmesinden tüm satış kayıtları görüntülenebilir; seçilen bilet kullanıcı onayıyla iptal edilerek ilgili koltuk yeniden satışa açılabilir.

---

## OOP Prensiplerinin Uygulanışı

- **Soyutlama (Abstraction):** `Bilet` sınıfı `abstract` olarak tanımlanmış, doğrudan örneklenmesi kapatılmış ve alt sınıflar için zorunlu `FiyatHesapla()` sözleşmesini belirlemiştir.
- **Kalıtım (Inheritance):** `NormalBilet` ve `VipBilet` sınıfları `Bilet` sınıfından; `KoltukHaritasiKontrolu` ise WinForms `UserControl` sınıfından kalıtım alır.
- **Çok Biçimlilik (Polymorphism):** `Sepet` sınıfı biletlerin alt türünü bilmeden `Bilet` referansı üzerinden `FiyatHesapla()` metodunu çağırır; çalışma zamanında `NormalBilet` (`1x`) veya `VipBilet` (`2x`) kendi ezdiği (`override`) metodu çalıştırır. Benzer şekilde `KoltukHaritasiKontrolu`, `OnPaint` ve fare olaylarını override eder.
- **Kapsülleme (Encapsulation):** `Koltuk.Durum` özelliği `private set` ile korunur ve yalnızca iş kurallarını denetleyen `Kilitle()`, `SerbestBirak()`, `Sat()` metotlarıyla güncellenir. `Sepet` içindeki bilet listesi dışarıya yalnızca salt-okunur (`IReadOnlyList<Bilet>`) olarak açılır.
- **Bileşim (Composition) ve Tek Sorumluluk İlkesi (SRP):** `Sepet` sınıfı `Etkinlik` ve `Bilet` nesnelerini barındırarak yalnızca sepet/fiyat kurallarını yönetir; SQL erişimi `Veri` ve `Servisler` katmanında, çizim matematiği `Kontroller` katmanında, kullanıcı etkileşimi `Formlar` katmanında izole edilmiştir.

---

## Kurulum ve Çalıştırma

1. **Veritabanını Oluşturun:**
   Microsoft SQL Server Management Studio (SSMS) veya `sqlcmd` üzerinden sırasıyla şu dosyaları çalıştırın:
   - `Veritabani/sema.sql` (`evently_db` veritabanını ve tabloları oluşturur)
   - `Veritabani/veri.sql` (6 örnek etkinliği ve salon koltuk koordinatlarını ekler)
2. **Bağlantı Ayarını Yapılandırın:**
   `Evently/appsettings.local.json` dosyasını kendi SQL Server örneğinize göre düzenleyin:
   ```json
   {
     "ConnectionStrings": {
       "EventlyDb": "Server=localhost;Database=evently_db;Trusted_Connection=True;TrustServerCertificate=True;"
     }
   }
   ```
3. **Uygulamayı Başlatın:**
   Visual Studio ile `Evently.sln` dosyasını açıp projeyi derleyin ve çalıştırın (`F5`) veya terminalden `dotnet run --project Evently` komutunu kullanın.

---

## Bilinen Sınırlamalar
- Geçici 2 dakikalık koltuk kilitleri uygulama belleğinde (`Sepet` / `KoltukDurumu.Kilitli`) tutulmaktadır. Farklı istemciler aynı anda aynı koltuğu geçici olarak seçebilse de, veritabanı transaction ve `UNIQUE` kısıtı sayesinde yalnızca satın almayı ilk onaylayan işlem kabul edilir.
- Ödeme adımı eğitim amaçlı simülasyondur; gerçek ödeme ağ geçidi veya e-posta gönderim servisi entegrasyonu bulunmamaktadır.
