# Servis360 veritabanı tasarımı

```mermaid
erDiagram
    CUSTOMERS ||--o{ VEHICLES : owns
    VEHICLES ||--o{ APPOINTMENTS : receives
    EMPLOYEES ||--o{ APPOINTMENTS : handles
    APPOINTMENTS ||--o| SERVICE_RECORDS : produces
    SERVICE_RECORDS ||--o{ SERVICE_DETAILS : contains
    SERVICE_TYPES ||--o{ SERVICE_DETAILS : classifies
    SERVICE_RECORDS ||--o{ PAYMENTS : receives
    CUSTOMERS {
        bigint id PK
    }
    VEHICLES {
        bigint id PK
        bigint customer_id FK
        varchar license_plate UK
    }
    EMPLOYEES {
        bigint id PK
        varchar employee_code UK
    }
    APPOINTMENTS {
        bigint id PK
        bigint vehicle_id FK
        bigint employee_id FK
        timestamptz starts_at
        timestamptz ends_at
    }
    SERVICE_TYPES {
        bigint id PK
        numeric current_unit_price
    }
    SERVICE_RECORDS {
        bigint id PK
        bigint appointment_id FK,UK
    }
    SERVICE_DETAILS {
        bigint id PK
        bigint service_record_id FK
        bigint service_type_id FK
        numeric unit_price
    }
    PAYMENTS {
        bigint id PK
        bigint service_record_id FK
        numeric amount
    }
```

- Bir müşteri sıfır veya daha fazla araca sahiptir. Araç sahibi bilgisi araç üzerinden çözülür. Araç devri ve tarihsel sahiplik bu kapsamda modellenmez.
- Her randevu tek araç ve çalışanla ilişkilidir. Bir randevu en fazla bir servis kaydı oluşturur. Bir servis kaydı birden fazla işlem satırı ve ödeme içerebilir.
- Servis kayıtları ile servis türleri arasındaki çoka çok ilişkiyi `service_details` çözer. Aynı servis türü farklı satırlarda kullanılabilir.
- Randevu aralıkları yarı açıktır. Bitiş anında sıradaki randevu başlayabilir. İptal edilen randevu zaman dilimini serbest bırakır. Diğer durumlar aynı çalışan için çakışma hesabına girer.
- Servis kaydının randevu yabancı anahtarı silmeyi kısıtlar. Bağımlı kaydı olmayan randevular silinebilir.
- Servis satırına fiyat, satır oluşturulduğunda işlem için geçerli olan değer olarak yazılır. Katalog değişikliği geçmiş satıra yansımaz. Modül 9'daki servis tamamlama yordamı geçerli fiyatı katalogdan alarak satırı oluşturacaktır.
- Kısmi tahsilatlar ayrı ödeme satırlarıdır. Servis toplamı ile tahsilat toplamı ayrı hesaplanır. Fazla ödeme ve iade politikaları mevcut gereksinimlerde tanımlı değildir.

## Veri sözlüğü

Tüm tablolar `servis360` şemasındadır. Her tablodaki `id`, `bigint GENERATED ALWAYS AS IDENTITY` birincil anahtarıdır. Aşağıda yalnızca isteğe bağlı olarak işaretlenen alanlar NULL kabul eder. Tüm yabancı anahtarlar fiziksel silmeyi kısıtlar.

| Tablo | Alanlar ve kurallar |
| --- | --- |
| `customers` | `first_name`, `last_name` varchar(100) ve boş olamaz. `email` varchar(254) isteğe bağlı, boş olamaz ve küçük harfe göre benzersizdir. `phone` varchar(30) isteğe bağlıdır. |
| `vehicles` | `customer_id` bigint FK → customers. `license_plate` varchar(15) büyük ASCII harflerinden ve rakamlardan oluşur, benzersizdir. `make`, `model` varchar(100) ve boş olamaz. `model_year` smallint, 1886–9999. |
| `employees` | `first_name`, `last_name` varchar(100) ve boş olamaz. `employee_code` varchar(30) benzersiz ve boş olamaz. `is_active` boolean, varsayılan true. |
| `appointments` | `vehicle_id` ve `employee_id` bigint FK → vehicles ve employees. `starts_at`, `ends_at` timestamptz, bitiş başlangıçtan sonra. `status` varchar(20), varsayılan scheduled. Değerler scheduled, in_progress, completed, cancelled. `notes` text isteğe bağlıdır. |
| `service_types` | `name` varchar(120), benzersiz ve boş olamaz. `current_unit_price` numeric(12,2), sıfır veya daha büyük. |
| `service_records` | `appointment_id` bigint FK → appointments ve benzersiz. `completed_at` timestamptz. `notes` text isteğe bağlıdır. |
| `service_details` | `service_record_id` ve `service_type_id` bigint FK → service_records ve service_types. `quantity` integer, pozitif. `unit_price` numeric(12,2), sıfır veya daha büyük ve işlem fiyatını saklar. |
| `payments` | `service_record_id` bigint FK → service_records. `paid_at` timestamptz, varsayılan CURRENT_TIMESTAMP. `amount` numeric(12,2), pozitif. `method` varchar(20), cash, card veya transfer. |

Zaman alanlarında offset içeren giriş kullanılır. Zorunlu zaman alanları sonlu değer kabul eder. Uygulama Npgsql ile UTC değerleri yazacak ve gösterim ile aylık gelir takvimini Türkiye saatine çevirecektir. Para alanları TRY cinsindedir ve sonlu değer kabul eder.

## Normalizasyon ve kabul kontrolü

- **1NF** kapsamında alanlar tek değer içerir. İşlem ve ödeme listeleri ayrı satırlardır.
- **2NF** kapsamında tüm tablolar tek sütunlu anahtar kullanır ve satır nitelikleri satırın tamamına bağlıdır.
- **3NF** kapsamında müşteri, araç, çalışan ve katalog nitelikleri işlem tablolarında çoğaltılmaz. İşlem fiyatı servis detayına, güncel fiyat servis türüne bağlıdır. Satır ve servis toplamları sorgulanır.
- Sekiz varlık ile tüm PK ve FK bağlantıları tanımlıdır. PostgreSQL kısıtları çakışmayı ve bağlı randevu silmeyi engeller. Servis detayları geçmiş fiyatı, ödemeler çoklu tahsilatı destekler.
- SQL betikleri şemanın kaynağıdır. EF Core mevcut tablo adlarına ve türlerine eşlenecek. Uygulama başlangıcında `EnsureCreated` ve `Migrate` çalıştırılmayacak.
