# Evently - Etkinlik, Salon Oturma Planı ve Dinamik Biletleme Sistemi

## Proje Hakkında
Evently, üniversite Nesne Tabanlı Programlama (OOP) dersi kapsamında geliştirilmiş, **C# (.NET 10 Windows Forms)** ve **Microsoft SQL Server (MSSQL)** tabanlı masaüstü biletleme uygulamasıdır. Müşterilerin etkinlikleri incelemesini, her etkinliğe özel GDI+ ile çizilen salon oturma planı üzerinden koltuk seçmesini, VIP/Normal bilet türleri ve erken rezervasyon indirimleriyle dinamik fiyatlandırma görmesini ve satın alma işlemlerini SQL Server veritabanına güvenli bir şekilde kaydetmesini sağlar.

## Kullanılan Teknolojiler
- **Programlama Dili:** C# (.NET 10, `net10.0-windows`)
- **Arayüz:** Windows Forms (WinForms) + GDI+ (`System.Drawing`)
- **Veritabanı:** Microsoft SQL Server (`evently_db`, `Veritabani/sema.sql` ve `Veritabani/veri.sql`)
- **Veri Erişimi:** `Microsoft.Data.SqlClient` (Parametreli T-SQL sorguları ve Transaction)

## Proje Özellikleri
- Etkinlik listeleme ve kart tabanlı seçim ekranı (`AnaForm`)
- Her etkinliğe özel dinamik GDI+ salon oturma planı (`KoltukHaritasiKontrolu` - Tiyatro, Yarım Daire, Yelpaze, Açılı Bloklar)
- Yeniden boyutlandırmada en-boy oranı korunan ölçekleme ve döndürülmüş koltuklarda hassas tıklama algılama (`NoktadakiKoltuguBul`)
- VIP (2x) ve Normal (1x) bilet türleri (`VipBilet`, `NormalBilet`)
- Etkinliğe 15 gün veya daha fazla süre varsa otomatik %25 erken rezervasyon indirimi (`ErkenRezervasyonaUygunMu`)
- 2 dakikalık UTC tabanlı geçici koltuk rezervasyonu ve geri sayım sayacı (`Sepet`)

## OOP Prensiplerinin Uygulanışı
- **Kapsülleme (Encapsulation):** `Koltuk.Durum` yalnızca `Kilitle()`, `SerbestBirak()` ve `Sat()` metotları ile değiştirilebilir; satılmış koltuklar yeniden seçilemez veya serbest bırakılamaz.
- **Soyutlama ve Kalıtım (Abstraction & Inheritance):** `Bilet` soyut (`abstract`) sınıfı ortak bilet yapısını tanımlar; `NormalBilet` ve `VipBilet` bu sınıftan kalıtım alır.
- **Çok Biçimlilik (Polymorphism):** `FiyatHesapla()` metodu `NormalBilet` (1x) ve `VipBilet` (2x) sınıflarında override edilerek farklı fiyat hesaplamaları sağlar.
- **Bileşim (Composition):** `Sepet` sınıfı `Etkinlik` ve `List<Bilet>` nesnelerini içerir; `RezervasyonFormu` ise `KoltukHaritasiKontrolu`, `EtkinlikServisi` ve `RezervasyonServisi` bileşenlerini kullanır.
- **Tek Sorumluluk İlkesi (SRP):** Veri erişimi `Veri/Veritabani.cs` ve `Servisler/`, iş kuralları `Modeller/`, GDI+ çizimi `Kontroller/KoltukHaritasiKontrolu.cs`, arayüz olayları `Formlar/` içinde ayrılmıştır.

## Test Senaryoları
- Etkinlik listeleme ve etkinlik seçimi
- 6 farklı salon geometrisinin doğru çizimi ve yeniden boyutlandırma sonrası tıklama doğruluğu
- Normal (1x) ve VIP (2x) bilet fiyatları ile 15+ gün kalan etkinliklerde %25 indirim
- 2 dakikalık rezervasyon süresinin başlaması, sıfırlanması ve dolduğunda koltukların serbest kalması

## Bilinen Sınırlamalar
- Geçici koltuk rezervasyonları yalnızca uygulama belleğinde tutulur; farklı bilgisayarlardaki oturumlar aynı koltuğu geçici olarak seçebilir ancak veritabanı düzeyinde yalnızca ilk onaylanan satış geçerli olur.
- Ödeme işlemi simülasyon amaçlıdır; gerçek ödeme altyapısı ve e-posta gönderimi bulunmamaktadır.
