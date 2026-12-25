# Evently - Etkinlik, Salon Oturma Planı ve Dinamik Biletleme Sistemi

## Proje Hakkında
Evently, üniversite Nesne Tabanlı Programlama (OOP) dersi kapsamında geliştirilmiş, **C# (.NET 10 Windows Forms)** ve **Microsoft SQL Server (MSSQL)** tabanlı masaüstü biletleme uygulamasıdır. Müşterilerin etkinlikleri incelemesini, her etkinliğe özel GDI+ ile çizilen salon oturma planı üzerinden koltuk seçmesini, VIP/Normal bilet türleri ve erken rezervasyon indirimleriyle dinamik fiyatlandırma görmesini ve satın alma işlemlerini SQL Server veritabanına güvenli bir şekilde kaydetmesini sağlar.

## Kullanılan Teknolojiler
- **Programlama Dili:** C# (.NET 10, `net10.0-windows`)
- **Arayüz:** Windows Forms (WinForms) + GDI+ (`System.Drawing`)
- **Veritabanı:** Microsoft SQL Server (`evently_db`, SSMS üzerinden yönetim)
- **Veri Erişimi:** `Microsoft.Data.SqlClient` (Parametreli T-SQL sorguları ve Transaction)

## Proje Özellikleri
- Etkinlik listeleme, arama ve kategoriye göre filtreleme
- Her etkinliğe özel dinamik GDI+ salon oturma planı (Tiyatro, Yarım Daire, Yelpaze, Açılı Bloklar)
- Yeniden boyutlandırmada en-boy oranı korunan ölçekleme ve döndürülmüş koltuklarda hassas tıklama algılama
- VIP (2x) ve Normal (1x) bilet türleri
- Etkinliğe 15 gün veya daha fazla süre varsa otomatik %25 erken rezervasyon indirimi
- 2 dakikalık UTC tabanlı geçici koltuk rezervasyonu ve geri sayım sayacı

## OOP Prensiplerinin Uygulanışı
- **Encapsulation:** `Seat.Status` yalnızca `Lock()`, `Release()` ve `Sell()` metotları ile değiştirilebilir; satılmış koltuklar yeniden seçilemez veya serbest bırakılamaz.
- **Abstraction & Inheritance:** `Ticket` soyut (abstract) sınıfı ortak bilet yapısını tanımlar; `NormalTicket` ve `VipTicket` bu sınıftan kalıtım alır.
- **Polymorphism:** `CalculatePrice()` metodu `NormalTicket` (1x) ve `VipTicket` (2x) sınıflarında override edilerek farklı fiyat hesaplamaları sağlar.
- **Composition:** `Cart` sınıfı `Event` ve `List<Ticket>` nesnelerini içerir; `BookingForm` ise `SeatMapControl`, `EventService` ve `BookingService` bileşenlerini kullanır.
- **Single Responsibility Principle:** Veri erişimi `Data/Database.cs` ve `Services/`, iş kuralları `Models/`, GDI+ çizimi `Controls/SeatMapControl.cs`, arayüz olayları `Forms/` içinde ayrılmıştır.

## Test Senaryoları
- Etkinlik listeleme, arama ve kategori filtreleme
- 6 farklı salon geometrisinin doğru çizimi ve yeniden boyutlandırma sonrası tıklama doğruluğu
- Normal (1x) ve VIP (2x) bilet fiyatları ile 15+ gün kalan etkinliklerde %25 indirim
- 2 dakikalık rezervasyon süresinin başlaması, sıfırlanması ve dolduğunda koltukların serbest kalması

## Bilinen Sınırlamalar
- Geçici koltuk rezervasyonları yalnızca uygulama belleğinde tutulur; farklı bilgisayarlardaki oturumlar aynı koltuğu geçici olarak seçebilir ancak veritabanı düzeyinde yalnızca ilk onaylanan satış geçerli olur.
- Ödeme işlemi simülasyon amaçlıdır; gerçek ödeme altyapısı ve e-posta gönderimi bulunmamaktadır.
