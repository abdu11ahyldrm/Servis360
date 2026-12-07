# SERVİS360 — ARAÇ BAKIM VE SERVİS YÖNETİM SİSTEMİ

## 1. Proje bilgileri

- Proje adı: Servis360
- Proje türü: Veritabanı destekli web uygulaması
- Dersler: Veritabanı Yönetim Sistemleri ve İleri Web Programlama
- Son teslim: 27 Aralık 2026, 23.59
- Hedef bitiş: 13 Aralık 2026
- Geliştirme yöntemi: Modüler, eğitim odaklı ve aşamalı geliştirme

## 2. Projenin amacı

Otomotiv servis işletmelerinin müşteri, araç, randevu, bakım, personel ve ödeme süreçlerini dijital ortamda yönetmesini sağlayan bir web uygulaması geliştirmek.

Proje hem akademik gereksinimleri karşılamalı hem de profesyonel yazılım portföyünde sergilenebilecek nitelikte olmalıdır.

## 3. Kullanılacak teknolojiler

- C#
- ASP.NET Core MVC
- PostgreSQL
- Entity Framework Core
- Npgsql
- HTML5
- CSS3
- Bootstrap
- Razor
- Git ve GitHub
- Trello
- Visual Studio Code
- pgAdmin

## 4. Veritabanı tasarımı

Aşağıdaki sekiz temel varlık kullanılacaktır:

1. Customers — Müşteriler
2. Vehicles — Araçlar
3. Employees — Çalışanlar
4. Appointments — Randevular
5. ServiceTypes — Servis türleri
6. ServiceRecords — Servis kayıtları
7. ServiceDetails — Servis detayları
8. Payments — Ödemeler

Tablolar arasındaki ilişkiler uygun Primary Key ve Foreign Key yapılarıyla oluşturulacaktır.

Veritabanı üçüncü normal forma (3NF) uygun tasarlanacaktır.

ER diyagramı hazırlanacaktır.

- Aynı çalışana ait randevuların zaman aralıkları çakışamaz. Bu kural veritabanında uygulanarak eşzamanlı isteklerde de korunacaktır.
- Yalnızca ilişkili servis kaydı bulunmayan randevular fiziksel olarak silinebilecektir. İlişkili kayıtların kontrolsüz silinmesi yabancı anahtar kısıtlarıyla engellenecektir.
- Her servis detayında işlem tarihinde geçerli olan birim fiyat saklanacaktır. Daha sonraki fiyat değişiklikleri geçmiş servis tutarlarını etkilemeyecektir.
- Bir servis kaydı için birden fazla ödeme kaydedilebilecek ve kısmi ödeme desteklenecektir.

## 5. Veritabanı dersi zorunlu isterleri

- En az 6 varlık kullanımı.
- Normalizasyon içeren uygun varlık ilişki modeli.
- Uygun anahtar ve veri bütünlüğü stratejileri.
- En az 3 farklı türde toplam en az 5 constraint.
- Sorgu performansını artırmaya yönelik stratejiler.
- En az 2 Stored Procedure.
- En az 5 veritabanı View'i.
- En az 2 kullanıcı tanımlı Function.
- Uygun kullanıcı ve uygulama yetkilendirmesi.
- Veri maskeleme işlemleri.
- Çalışan ön yüz tasarımı.

## 6. Planlanan veritabanı View'leri

- vw_customer_vehicles
- vw_active_appointments
- vw_service_history
- vw_monthly_revenue
- vw_employee_workload

`vw_monthly_revenue` aylık geliri ödeme tarihine göre gruplandırılan gerçekleşmiş tahsilatlardan hesaplayacaktır. `vw_employee_workload` çalışan başına aktif randevuları esas alacaktır.

Maskeleme işlemleri için gerektiğinde ek View oluşturulacaktır.

## 7. Planlanan Stored Procedure'ler

- sp_create_appointment: Servis randevusu oluşturma.
- sp_complete_service: Servis işlemini tamamlama.

## 8. Planlanan Function'lar

- fn_service_total: Servis işleminin toplam maliyetini hesaplama.
- fn_customer_total_spending: Müşterinin toplam harcamasını hesaplama.

## 9. Veritabanı performansı ve güvenliği

- Uygun sütunlarda index kullanımı.
- EXPLAIN ANALYZE ile sorgu performansı değerlendirmesi.
- Primary Key, Foreign Key, UNIQUE, CHECK ve NOT NULL kısıtları.
- PostgreSQL rol ve yetki yönetimi.
- GRANT ve REVOKE kullanımı.
- Kişisel bilgilerin uygun şekilde maskelenmesi.
- Veritabanı bağlantı bilgilerinin güvenli saklanması.
- Gerçek kişisel bilgiler yerine sentetik test verilerinin kullanılması.

Uygulama ve raporlama için PostgreSQL rolleri tanımlanacak ve her role görevi için gereken yetkiler verilecektir. Maskelenmiş raporları okuyan rolün, maskelenen alanların bulunduğu kaynak tablolara doğrudan erişimi engellenecektir. Web uygulamasında kullanıcı girişi, iki dersin zorunlu isterleri tamamlandıktan sonra değerlendirilecektir.

Veritabanı şeması belirlenen sırayla çalıştırılan SQL dosyalarıyla yönetilecektir. EF Core model eşlemeleri bu dosyaların oluşturduğu tablo, sütun, anahtar ve ilişkilerle uyumlu olacaktır.

## 10. İleri web programlama dersi — Birinci ister grubu

- En az 3 Controller oluşturulmalıdır.
- Her Controller içerisinde minimum 2 View bulunmalıdır.
- View'ler responsive olmalıdır.
- CSS ile profesyonel arayüz tasarımı yapılmalıdır.
- En az bir sayfada Razor ile dinamik liste veya tablo oluşturulmalıdır.

## 11. İleri web programlama dersi — İkinci ister grubu

Birinci ister grubundaki bütün gereksinimler korunmalıdır.

- En az 1 ViewComponent kullanılmalıdır.
- En az 1 PartialView kullanılmalıdır.
- Bu bileşenler farklı sayfalarda uygun senaryolarla gösterilmelidir.
- Kullanıcının bir sayfada girdiği veriler başka bir sayfada görüntülenebilmelidir.
- Form elemanları HtmlHelpers ile oluşturulmalıdır.

## 12. İleri web programlama dersi — Üçüncü ister grubu

Önceki bütün isterler korunmalıdır.

- En az bir ekleme işlemi.
- En az bir silme işlemi.
- En az bir güncelleme işlemi.
- İşlemler canlı PostgreSQL veritabanına yansımalıdır.
- Sunum sırasında değişiklikler hem web arayüzünde hem veritabanında gösterilebilmelidir.

Silme işlemi randevu yönetiminde gösterilecektir. İlişkili servis kaydı bulunmayan bir randevunun PostgreSQL'den fiziksel olarak silindiği ve ilişkili servis kaydı olan bir randevunun silinmesinin engellendiği doğrulanacaktır.

## 13. Planlanan Controller ve View yapısı

### CustomersController
- Index
- Create
- Edit
- Details

### VehiclesController
- Index
- Create
- Edit

### AppointmentsController
- Index
- Create
- Edit
- Delete — Silme onay ekranı.

### DashboardController
- Index
- Reports

### ServiceRecordsController
- Index — Servis kayıtlarının listesi.
- Details — Servis işlemleri, işlem tarihindeki birim fiyatlar ve toplam tutar.

### PaymentsController
- Index — Tahsilatların listesi.
- Create — Servis kaydına tam veya kısmi ödeme girişi.

### EmployeesController
- Index — Çalışanların listesi.
- Details — Çalışan bilgileri ve aktif randevulara dayalı iş yükü.

Toplam 7 Controller ve 19 temel View planlanmaktadır.

## 14. Tekrar kullanılabilir web bileşenleri

- ViewComponent: Güncel servis ve randevu özeti. Yönetim panelinin ana sayfasında ve randevu listesinde kullanılacaktır.
- PartialView: Tekrar kullanılabilir randevu kartı. Randevu listesinde ve çalışan detay sayfasında kullanılacaktır.
- Shared Layout: Ortak menü ve sayfa tasarımı.

## 15. Kullanıcı arayüzü

- Profesyonel yönetim paneli.
- Sol navigasyon menüsü.
- Dinamik istatistik kartları.
- Müşteri yönetim ekranları.
- Araç yönetim ekranları.
- Randevu yönetim ekranları.
- Servis geçmişi ve raporlama ekranları.
- Çalışan listesi, çalışan detayları, tahsilat listesi ve ödeme girişi ekranları.
- Responsive masaüstü ve mobil tasarım.
- Kullanıcı dostu form ve hata mesajları.

## 16. Proje teslim gereksinimleri

- Herkese açık GitHub reposu.
- Herkese görünür proje yönetim panosu.
- README.md dokümantasyonu.
- Çalıştırma sırası belgelenmiş veritabanı kurulum SQL dosyaları.
- Sentetik örnek veriler.
- ER diyagramı.
- Öğretim üyesinin verdiği sunum şablonuna uygun sunum.
- Sunumda GitHub ve Trello bağlantıları.
- Canlı uygulama demosu. Öncelik, çalışan bir PostgreSQL bağlantısıyla yerel bilgisayarda gösterilebilen bir demodur.
- Bütün akademik isterlerin karşılandığını gösteren kontrol listesi.

## 17. Eğitim gereksinimleri

AGENTS.md dosyasındaki bütün eğitim kuralları uygulanmalıdır.

Oluşturulan kaynak kodlarda öğretici Türkçe yorum satırları bulunmalıdır.

Her geliştirme aşamasında kullanılan teknolojilerin, kodların ve dosyaların mantığı açıklanmalıdır.

Proje tek seferde oluşturulmamalı, modüller halinde geliştirilmelidir.

## 18. Başarı kriterleri

- Uygulama hatasız derlenebilmeli ve çalıştırılabilmelidir.
- PostgreSQL ile gerçek veritabanı bağlantısı kurulmalıdır.
- Zorunlu akademik isterler karşılanmalıdır.
- Kullanıcı arayüzü profesyonel ve responsive olmalıdır.
- Öğrenci sunum sırasında kodları, mimariyi ve veritabanı işlemlerini açıklayabilmelidir.
- Proje tekrar kurulabilir ve sürdürülebilir olmalıdır.
