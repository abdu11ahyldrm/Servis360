# Servis360

Araç bakım ve servis yönetimi uygulaması. .NET 10 ASP.NET Core MVC arayüzü müşteri ve araç kayıtlarını PostgreSQL üzerinden yönetir.

## PostgreSQL kurulumu

PostgreSQL 18 ve `btree_gist` eklenti dosyaları gerekir. İlk çalıştırmada veritabanı oluşturabilen ve eklentiyi kurabilen bir yerel hesap kullanın. PowerShell komutlarını depo kökünde çalıştırın. `psql.exe` farklı bir konumdaysa yolu değiştirin. Parolayı terminal isteminde girin.

```powershell
$psql = 'C:/Program Files/PostgreSQL/18/bin/psql.exe'
& $psql -X -h 127.0.0.1 -U postgres -d postgres -f database/setup.psql
```

Kurulum UTF8 kodlamalı `servis360` veritabanını oluşturur, şema ve sentetik veriyi yükler, örnek sorguları ve kısıt testlerini çalıştırır. Aynı isimde veritabanı varsa kurulum ilk adımda durur. Her yazma betiği ayrı işlem kullanır. Kurulum kesilirse mevcut şemayı inceleyip yalnızca eksik adımı çalıştırın. Örnek sorgular ve testler satır değişikliklerini geri alır. Identity sayaçlarında boşluk oluşabilir.

Windows terminalinde Türkçe çıktı bozuk görünüyorsa `psql` çalıştırmadan önce `chcp 65001` ve `[Console]::OutputEncoding = [System.Text.UTF8Encoding]::new($false)` komutlarını çalıştırın. `04-verify.sql` sunucu kodlamasını ayrıca denetler.

```powershell
$env:PGCLIENTENCODING = 'UTF8'
& $psql -X -v ON_ERROR_STOP=1 -h 127.0.0.1 -U postgres -d servis360 -f database/04-verify.sql
```

| Dosya | İçerik |
| --- | --- |
| `database/00-create-database.sql` | Ayrı UTF8 veritabanı |
| `database/01-schema.sql` | Sekiz tablo, kısıtlar ve indeksler |
| `database/02-demo-data.sql` | Sentetik örnek veriler |
| `database/03-queries.sql` | CRUD, JOIN ve toplama örnekleri |
| `database/04-verify.sql` | Kısıt ve bütünlük kontrolleri |

[ER diyagramı, veri sözlüğü ve EF Core eşleme kararları](docs/database-design.md)

## MVC uygulamasını yerelde çalıştırma

.NET 10 SDK gerekir. Önce PostgreSQL kurulumunu tamamlayın. Aşağıdaki PowerShell örneğinde kullanıcı adını yerel geliştirme hesabınızla değiştirin. Erişim için gerekli PostgreSQL yetkileri bu hesaba önceden verilmiş olmalıdır. Parolayı yalnızca maskeli isteme yazın. Bağlantı dizesi bu terminal oturumunda ortam değişkeni olarak kullanılır.

```powershell
$dbUser = Read-Host 'PostgreSQL geliştirme kullanıcısı'
$dbSecret = Read-Host 'PostgreSQL parolası' -AsSecureString
$dbCredential = [pscredential]::new($dbUser, $dbSecret)
$db = [System.Data.Common.DbConnectionStringBuilder]::new()
$db['Host'] = '127.0.0.1'
$db['Port'] = '5432'
$db['Database'] = 'servis360'
$db['Username'] = $dbUser
$db['Password'] = $dbCredential.GetNetworkCredential().Password
$env:ConnectionStrings__Servis360 = $db.ConnectionString
$db.Clear()
Remove-Variable dbCredential, dbSecret

dotnet run --project src/Servis360.Web -- --urls http://127.0.0.1:5180
```

Yerel adres `http://127.0.0.1:5180`. Uygulama durduğunda bağlantı değişkenini `Remove-Item Env:ConnectionStrings__Servis360` ile temizleyin. ASP.NET Core geliştirme ortamında `ConnectionStrings:Servis360` anahtarını User Secrets'tan da okuyabilir. Uygulama yerel geliştirme için kullanılır. Uzak kullanıcı erişiminden önce yetkilendirme yapılandırılmalıdır.

MVC projesi `src/Servis360.Web` altında `Controllers`, `Models`, `Data`, `ViewModels`, `Views` ve `wwwroot` klasörlerini kullanır. Npgsql, `servis360` şemasına açık tablo ve sütun eşlemeleriyle bağlanır. Şema değişiklikleri sıralı SQL betikleriyle uygulanır. Uygulama başlangıcı migration veya `EnsureCreated` çağırmaz.

## Uygulama doğrulaması

```powershell
dotnet build src/Servis360.Web
dotnet run --project tests/Servis360.SchemaCheck
```

Şema kontrolü, ortam değişkeniyle verilen veritabanından sekiz eşlenen varlığın tüm alanlarını salt okunur olarak sorgular. Bir örnek satırın bulunması için sentetik kurulum verisi gerekir.

CRUD testi için uygulamayı `setup.psql` ile hazırlanmış **atılabilir bir test veritabanına** bağlayın. Test örnek veriler ve geçici müşteri ile araç kayıtları üzerinde çalışır. Kesinti olursa geçici kayıtlar test veritabanında kalabilir.

```powershell
& ([scriptblock]::Create((Get-Content tests/Smoke-Crud.ps1 -Raw -Encoding UTF8))) `
  -BaseUrl http://127.0.0.1:5180/ -DisposableDatabase
```
