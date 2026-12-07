# Servis360

Araç bakım ve servis yönetimi uygulaması. Bu aşamada PostgreSQL şeması, sentetik veriler ve SQL doğrulama betikleri bulunur.

## PostgreSQL kurulumu

PostgreSQL 18 ve `btree_gist` eklenti dosyaları gerekir. İlk çalıştırmada veritabanı oluşturabilen ve eklentiyi kurabilen bir yerel hesap kullanın. PowerShell komutlarını depo kökünde çalıştırın. `psql.exe` farklı bir konumdaysa yolu değiştirin. Parolayı terminal isteminde girin.

```powershell
$psql = 'C:/Program Files/PostgreSQL/18/bin/psql.exe'
& $psql -X -h 127.0.0.1 -U postgres -d postgres -f database/setup.psql
```

Kurulum UTF8 kodlamalı `servis360` veritabanını oluşturur, şema ve sentetik veriyi yükler, örnek sorguları ve kısıt testlerini çalıştırır. Aynı isimde veritabanı varsa kurulum ilk adımda durur. Her yazma betiği ayrı işlem kullanır. Kurulum kesilirse mevcut şemayı inceleyip yalnızca eksik adımı çalıştırın. Örnek sorgular ve testler satır değişikliklerini geri alır. Identity sayaçlarında boşluk oluşabilir.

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
