# Servis360 öğrenme günlüğü

Proje ilerledikçe kullanılan teknoloji, ilgili dosya veya modül, kararın gerekçesi ve proje sonrası uygulama örneği buraya eklenir.

## Modül 1 — Geliştirme ortamı

| Konu | Projedeki kullanım ve karar | Proje sonrası uygulama |
| --- | --- | --- |
| VS Code, çalışma alanı ve uzantılar | C# ve C# Dev Kit, kod yazma ve hata ayıklama için hazırlanıyor. .NET 10 SDK ileride projeyi derleyecek. | Konsol uygulamasını derle, kesme noktası koy ve değişkenleri incele. |
| PowerShell ve dosya yönetimi | Kurulum dosyalarını, servis durumunu, portu ve araç sürümlerini kontrol etmek için kullanıldı. | Geçici klasörde dosya oluştur, listele ve bir komutun çıkış kodunu incele. |
| PostgreSQL kümesi, yerel ayar ve kodlama | Windows yerel ayar adı `initdb` hatasına yol açtı. Onarımda `builtin` ve `C.UTF-8` seçildi. Veri dizini ProgramData altında, sunucu Windows servisi olarak çalışıyor. | Ayrı bir deneme ortamında karakter kodlaması ile sıralama kurallarının etkisini karşılaştır. |
| `pg_isready`, `psql` ve pgAdmin | Servis durumu, bağlantı kabulü ve kimlik doğrulamalı SQL çalıştırma farklı kontrollerdir. | Bir deneme sunucusunda başarılı bağlantı ve yanlış parola sonuçlarını karşılaştır. |
| Git, GitHub ve Trello | Yerel sürüm geçmişi, teslim deposu ve görev panosu için kullanılır. | Bir deneme deposunda dal aç, değişiklikleri incele ve bir görev kartına bağla. |

## İleride eklenecek konular

- Modül 2–3. `docs/database-design.md` ve `database/` üzerinden 3NF, PK/FK, yarı açık zaman aralıkları ve GiST dışlama kısıtı. Proje sonrası alıştırmada iki oturumlu çakışma testi, kısıt hata kodları ve işlemlerin geri alınması incelenecek.
- Modül 4–8. MVC, Razor, EF Core, Npgsql, form doğrulama ve tekrar kullanılabilir bileşenler. Örnek çalışma olarak bir formun isteğini Controller'dan veritabanına kadar izle.
- Modül 9–12. SQL görünümleri, yordamlar, fonksiyonlar, indeksler, roller, veri maskeleme ve entegrasyon testleri. Örnek çalışma olarak bir sorgunun planını ve raporlama rolünün yetkilerini denetle.
