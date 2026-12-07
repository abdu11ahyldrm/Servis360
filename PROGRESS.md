# SERVİS360 — İLERLEME TAKİBİ

## Proje durumu

- Başlangıç: 5 Aralık 2026
- Son teslim: 27 Aralık 2026
- Mevcut aşama: Modül 1 — Geliştirme ortamı (devam ediyor)
- Uygulama kodlaması: Henüz başlamadı
- Servis360 veritabanı: Henüz oluşturulmadı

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

## Modül 1 kapanış kontrolü (6 Aralık 2026)

- [x] PowerShell ile çalışma klasörü, dosyalar, kurulum yolları ve araç sürümleri kontrol edildi. Ayrıntılı eğitim LEARNING.md dosyasına aktarıldı.
- [x] .NET SDK 10.0.404, VS Code 1.149.0 x64, C# 11.10.7 ve C# Dev Kit 11.12.6 çıktıda görüldü. Kısıtlı oturumda VS Code günlük dizinine yazma izni uyarısı verdi.
- [x] PostgreSQL servis durumu ve otomatik başlatma ayarı tekrar doğrulandı. `pg_isready` bağlantı kabul edildiğini bildirdi. pgAdmin 4 9.19 dosyası doğrulandı, Dashboard testi kullanıcı bildirimiyle kayda alındı.
- [x] Yerel Git deposu `main` dalıyla oluşturuldu. `git check-ignore` ile `debug.log` dosyasının dışlandığı doğrulandı. İlk commit ve uzak depo bağlantısı bekliyor.
- [x] Yeni çalışma stratejisi AGENTS.md dosyasına işlendi. ROADMAP.md çalışma yöntemi uyumlu hâle getirildi ve LEARNING.md oluşturuldu.
- [ ] Etkin PostgreSQL kodlaması için mevcut pgAdmin oturumunda `SHOW server_encoding;` sorgusunun sonucu bekleniyor.
- [ ] GitHub hesabını bağla. Mevcut Servis360 deposunu kontrol et veya boş herkese açık depo oluştur. Uzak bağlantıyı yapılandır, ilk commit ve push için onay al.
- [ ] Trello hesabını bağla. Mevcut Servis360 panosunu kontrol et veya panoyu oluştur. `Yapılacak`, `Devam Ediyor` ve `Tamamlandı` listelerine yol haritasındaki modül kartlarını yerleştir ve teslim için görünürlüğü doğrula.

Modül 1 açık maddeler nedeniyle devam ediyor. Modül 2 kullanıcı onayı bekliyor.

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
- [ ] PostgreSQL sunucu kodlamasını kimlik doğrulamalı bir oturumda `SHOW server_encoding;` ile doğrula.
- [ ] Trello panosunu ve modül kartlarını hazırla. Teslim için pano görünürlüğünü doğrula.

### Modül 2 hazırlığı

- Tasarım girdisi PROJECT.md dosyasındaki sekiz varlık ve veri bütünlüğü kurallarıdır. Onay sonrası alanlar, veri tipleri, anahtarlar, ilişki çoklukları, 3NF ve ER diyagramı hazırlanacak.
- Kritik tasarım konuları çalışan randevularının çakışması, servis kaydı bulunan randevunun silinmesinin engellenmesi, geçmiş birim fiyatının korunması ve kısmi ödemedir. Randevu ile servis kaydı arasındaki çokluk, çakışma hesabına katılan randevu durumları, para hassasiyeti ve zaman alanlarının türü tasarım sırasında netleştirilecek.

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
