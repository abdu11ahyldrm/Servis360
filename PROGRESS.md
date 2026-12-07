# SERVİS360 — İLERLEME TAKİBİ

## Proje durumu

- Başlangıç: 5 Aralık 2026
- Son teslim: 27 Aralık 2026
- Hedef bitiş: 13 Aralık 2026
- Mevcut aşama: Modül 4 tamamlandı. Modül 5 bağlantı eşlemeleri ve ilk müşteri/araç CRUD akışları geçici PostgreSQL örneğinde doğrulandı.
- Uygulama kodlaması: .NET 10 MVC, ortak düzen ve ilk iki yönetim ekranı hazır.
- Servis360 veritabanı: Kalıcı Windows servisinde kuruldu. Kullanıcının paylaştığı SQL çıktısı UTF8 ve bütünlük testlerinin geçtiğini gösteriyor.

## Tamamlanan görevler

- [x] VS Code kurulumu
- [x] Codex eklentisinin kurulumu
- [x] ChatGPT hesabının bağlanması
- [x] Servis360 proje klasörünün oluşturulması
- [x] İlk Codex kullanımının gerçekleştirilmesi
- [x] AGENTS.md eğitim kurallarının hazırlanması
- [x] PROJECT.md proje isterlerinin hazırlanması
- [x] Codex ile ön gereksinim analizi

- [x] Tasarım kararlarının PROJECT.md dosyasına eklenmesi
- [x] ROADMAP.md dosyasının oluşturulması
- [x] PROGRESS.md dosyasının hazırlık kayıtları açısından doğrulanması

6 Aralık 2026 — Dört proje belgesi birlikte incelendi. Bu kontrolde yalnızca PROGRESS.md güncellendi. Geliştirme araçlarının kontrolleri ve uygulama testleri henüz yapılmadı.

## Modül 1 — Doğrulanan işlemler (6 Aralık 2026)

- [x] Windows 11 Pro 26H2 (26300.9974) ve Intel Core i7-11800H işlemcinin x64 mimarisi doğrulandı.
- [x] `winget --version` normal Windows oturumunda `v1.29.380` döndürdü.
- [x] WinGet ile Microsoft .NET 10 LTS SDK 10.0.404 x64 kuruldu. `dotnet --list-sdks` hem 7.0.410 hem 10.0.404 sürümünü gösterdi. `dotnet --info` etkin SDK'nın 10.0.404 ve mimarinin x64 olduğunu doğruladı.
- [x] Microsoft Marketplace üzerinden C# 11.10.7 ve C# Dev Kit 11.12.6 kuruldu. `code --list-extensions --show-versions` iki sürümü de doğruladı.
- [x] PostgreSQL 18.7-2 x64 EDB yükleyicisi indirildi. SHA256 özeti WinGet paketindeki değerle eşleşti ve Authenticode imzası geçerli çıktı.
- [x] Git for Windows kuruldu. `git --version` güncel PATH ile `2.56.1.windows.1` döndürdü.

### PostgreSQL kurulum teşhisi (6 Aralık 2026)

- PostgreSQL 18.7 sunucu ve istemci dosyaları ile pgAdmin 4 9.19 çalıştırılabilir dosyası doğrulandı. `psql --version` başarılı oldu.
- EDB kurulum günlüğünde ilk hata `initdb` aşamasında görüldü. Windows'un varsayılan Türkçe yerel ayar adındaki ASCII dışı karakter nedeniyle veritabanı kümesi oluşturulamadı.
- `postgresql-x64-18` Windows servisi kayıtlı değildi. 5432 portunda dinleyici bulunmadı ve `pg_isready` yerel adresten yanıt alamadı.

### PostgreSQL onarımı ve doğrulama (6 Aralık 2026)

- Kullanıcı bildirimi: `initdb`, `C.UTF-8` ve `builtin` yerel ayar sağlayıcısıyla başarıyla tamamlandı. Yeni veri dizini `C:\ProgramData\PostgreSQL\18\data` için Windows erişim izinleri düzenlendi.
- Kullanıcı testi: `psql` ile kimlik doğrulamalı bağlantı kuruldu ve `SELECT 1;` başarılı oldu. pgAdmin 4 üzerinden `PostgreSQL 18 Local` bağlantısı kuruldu ve Dashboard görüntülendi.
- [x] Windows servisi `postgresql-x64-18` çalışıyor (`Running`). Başlangıç türü `Automatic` ve servis yapılandırması `AUTO_START` olarak doğrulandı. Servis yeni veri dizinini kullanıyor.
- [x] `pg_isready`, `127.0.0.1:5432` için `accepting connections` döndürdü. Çıkış kodu `0`.
- [ ] Etkin sunucu kodlaması: `SHOW server_encoding;` parola gerektirdiği için bu oturumda çalıştırılamadı. `UTF8` sonucu kimlik doğrulamalı oturumda kontrol edilecek.

## Modül 1 kapanış kontrolü — ilk durum (6 Aralık 2026)

- [x] PowerShell ile çalışma klasörü, dosyalar, kurulum yolları ve araç sürümleri kontrol edildi. Ayrıntılı eğitim LEARNING.md dosyasına aktarıldı.
- [x] .NET SDK 10.0.404, VS Code 1.149.0 x64, C# 11.10.7 ve C# Dev Kit 11.12.6 çıktıda görüldü. Kısıtlı oturumda VS Code günlük dizinine yazma izni uyarısı verdi.
- [x] PostgreSQL servis durumu ve otomatik başlatma ayarı tekrar doğrulandı. `pg_isready` bağlantı kabul edildiğini bildirdi. pgAdmin 4 9.19 dosyası doğrulandı, Dashboard testi kullanıcı bildirimiyle kayda alındı.
- [x] Yerel Git deposu `main` dalıyla oluşturuldu. `git check-ignore` ile `debug.log` dosyasının dışlandığı doğrulandı. İlk commit ve uzak depo bağlantısı bekliyor.
- [x] Yeni çalışma stratejisi AGENTS.md dosyasına işlendi. ROADMAP.md çalışma yöntemi uyumlu hâle getirildi ve LEARNING.md oluşturuldu.
- [ ] Etkin PostgreSQL kodlaması için mevcut pgAdmin oturumunda `SHOW server_encoding;` sorgusunun sonucu bekleniyor.
- [ ] GitHub hesabını bağla. Mevcut Servis360 deposunu kontrol et veya boş herkese açık depo oluştur. Uzak bağlantıyı yapılandır, ilk commit ve push için onay al.
- [ ] Trello hesabını bağla. Mevcut Servis360 panosunu kontrol et veya panoyu oluştur. `Yapılacak`, `Devam Ediyor` ve `Tamamlandı` listelerine yol haritasındaki modül kartlarını yerleştir ve teslim için görünürlüğü doğrula.

6 Aralık itibarıyla Modül 1 açık maddeleri ve Modül 2 onayı bekleniyordu. Güncel durum için 7 Aralık kapanış kaydına bakın.

### Modül 1 yeniden kontrolü (7 Aralık 2026)

- `postgresql-x64-18` durumu `Running`, başlangıç türü `Automatic` ve servis yapılandırması `AUTO_START`. Servis `C:\ProgramData\PostgreSQL\18\data` dizinini kullanıyor. `pg_isready`, `127.0.0.1:5432` için `accepting connections` döndürdü (çıkış kodu `0`).
- .NET SDK `10.0.404`, pgAdmin 4 `9.19` ve Git `2.56.1.windows.1` yeniden doğrulandı. Yerel depo `main` dalında, `debug.log` hariç tutuluyor.
- `SHOW server_encoding;` sorgusu kimlik doğrulaması gerektirdi. Etkin kodlama kontrolü açık.
- Yerel depoda commit ve uzak bağlantı bulunamadı. GitHub ve Trello hesap bağlantıları bu oturumda mevcut değildi. Depo ve pano hazırlığı ile teslim görünürlüğü doğrulanmayı bekliyor.

### GitHub yayını (7 Aralık 2026)

- [x] `origin`, `https://github.com/abdu11ahyldrm/Servis360.git` adresine bağlandı. GitHub API deponun herkese açık olduğunu doğruladı. İlk push öncesi `git ls-remote` dal veya etiket döndürmedi.
- [x] İlk commit öncesinde çalışma ağacındaki altı yayın adayı incelendi ve hassas bilgi kalıplarıyla eşleşme bulunmadı. Git geçmişinde mevcut commit veya referans yoktu. Commit yazarı ve kaydedicisi için GitHub `noreply` adresi kullanıldı. `.gitignore` kuralları yerel günlükler, .NET çıktıları, geliştirme yapılandırması ve anahtar dosyaları için kontrol edildi.
- [x] `fa4f693` commit'i `main` dalına gönderildi. Uzak dalın commit kimliği eşleşti ve GitHub API `.gitignore`, `AGENTS.md`, `LEARNING.md`, `PROGRESS.md`, `PROJECT.md` ve `ROADMAP.md` dosyalarını listeledi.
- .NET SDK `10.0.404` tekrar doğrulandı. Henüz bir .NET proje dosyası olmadığı için uygulama derlemesi veya uygulama testi yapılmadı.
- [x] Kullanıcı, PostgreSQL kodlama kontrolünü ve Trello panosu ile görev kartlarının oluşturulduğunu bildirdi.

### Modül 1 kapanışı (7 Aralık 2026)

- Yerel `main` ile GitHub `main` başlangıç commit'i `2888332` eşleşti.
- PostgreSQL Windows servisi çalışıyor. `pg_isready`, `127.0.0.1:5432` için bağlantı kabul edildiğini doğruladı. Kodlama kontrolünün tamamlandığı kullanıcı beyanıdır. Doğrudan SQL sorgusu yerel kimlik doğrulaması gerektirdi.
- Trello panosu ile görev kartlarının oluşturulduğu kullanıcı beyanıdır. Pano bağlantısı ve erişim olmadığından görünürlük doğrudan doğrulanamadı.
- Geliştirme ortamı kapanışı kaydedildi. Kullanıcı Modül 2 ve Modül 3 çalışmalarına geçişi onayladı.

## Modül 2 — Veritabanı tasarımı (7 Aralık 2026)

- [x] Sekiz varlık, alan ve veri tipleri, PK/FK, ilişki çoklukları, 3NF değerlendirmesi ve Mermaid ER diyagramı `docs/database-design.md` dosyasında belgelendi.
- [x] PROJECT.md ile kabul kontrolü yapıldı. Aynı çalışana ait çakışan aralıklar dışlama kısıtıyla önleniyor. Randevu başına en fazla bir servis kaydı var. İşlem fiyatı satırda saklanıyor ve kısmi tahsilatlar ayrı ödeme satırlarına yazılıyor.
- [x] Şema yönetimi SQL betiklerine bırakıldı. EF Core mevcut şemaya eşlenecek.

## Modül 3 — PostgreSQL uygulamaları (7 Aralık 2026)

- [x] `database/` altında veritabanı oluşturma, şema, sentetik veri, örnek sorgular ve bütünlük testleri yazıldı. `README.md` kurulum ve yeniden doğrulama komutlarını içeriyor.
- [x] Ayrı bir PostgreSQL örneğinde `setup.psql` sıfırdan ve çıkış kodu 0 ile tamamlandı. UTF8, sekiz tablo, PK/FK, NOT NULL, UNIQUE, CHECK, CREATE/INSERT/SELECT/UPDATE/DELETE, JOIN ve GROUP BY kontrol edildi.
- [x] Bağlı randevunun silinmesinin engellendiği, bağsız randevunun silinebildiği, geçmiş fiyatın katalog değişiminde korunduğu ve iki kısmi ödemenin kaydedildiği doğrulandı. Örnek toplamlar 1.550 TL servis, 700 TL tahsilat ve 850 TL bakiye.
- [x] İki oturumla eşzamanlı çakışma testi geçildi. İkinci işlem ilk işlemin bitmesini bekledi ve çakışan ekleme reddedildi.
- [x] Kalıcı Windows servisi bağlantı kabul etti. Kullanıcının kimlik doğrulamalı `setup.psql` çıktısında veritabanı ve sekiz tablo oluşturuldu, sentetik veri yüklendi ve `04-verify.sql` UTF8 ile bütünlük kontrollerini tamamladı. Örnek sorgular ve test değişiklikleri geri alındı. Modül 3 kapatıldı.
- Trello takibi için Modül 1 ve Modül 2 kartlarına kapanış kanıtları, Modül 3 kartına geçici örnek testleri ve kalıcı kurulum maddesi, Modül 4 kartına MVC iskeleti ve ilk çalıştırma kabulü eklenebilir.

## Modül 4 ve ilk yönetim ekranları (7 Aralık 2026)

- [x] `src/Servis360.Web` altında .NET 10 MVC projesi oluşturuldu. Razor ortak düzeni, Türkçe navigasyon ve ana sayfa HTTP 200 ile doğrulandı.
- [x] EF Core/Npgsql ile sekiz varlık mevcut `servis360` şemasına eşlendi. SQL şemayı yönetir. Bağlantı çevre değişkeni veya geliştirme ortamında User Secrets üzerinden alınır.
- [x] Müşteri ve araç listeleme, detay, ekleme, düzenleme ve silme işlemleri tamamlandı. HtmlHelpers, sunucu tarafı doğrulama, CSRF denetimi, benzersizlik hataları ve ilişki koruması eklendi.
- [x] `dotnet build` sıfır hata ve uyarıyla tamamlandı. Ayrı PostgreSQL 18 örneğinde SQL kurulum/test betiği, `tests/Servis360.SchemaCheck` ve `tests/Smoke-Crud.ps1` geçti. CRUD testi HTTP 400, 404 ve 409 yanıtlarını da denetledi.
- [ ] Kalıcı Windows veritabanıyla EF Core bağlantısını salt okunur şema kontrolüyle doğrula. Ardından randevu yönetimi ve kalan akademik isterler yol haritasına göre devam edecek.
- Trello'da Modül 4 kartı kapatılabilir. Modül 5 ve Modül 7 kartlarına geçen eşleme ve ilk CRUD testleri eklenebilir. Kalıcı bağlantı ve randevu CRUD işleri açık kalır.

## Öğrenilen kavramlar

- IDE ve kod editörü
- Extension
- Workspace
- Prompt
- Markdown
- AGENTS.md
- Gereksinim analizi

## Doğrulanması gereken konular

- İki ders için aynı uygulamanın kabul edilmesi
- İleri web dersinin kesin teslim tarihi
- Web kullanıcı giriş sistemi beklentisi
- İnternet üzerinden yayınlama gereksinimi
- Öğretim üyesinin sunum şablonu

## İlerleme kayıt kuralları

Her modül sonunda tarih, tamamlanan görevler, değiştirilen dosyalar, öğrenilen kavramlar, test sonuçları, karşılaşılan hatalar ve sıradaki görev kaydedilecektir.

Tamamlanmamış veya test edilmemiş işlemler başarılı olarak işaretlenmeyecektir.
