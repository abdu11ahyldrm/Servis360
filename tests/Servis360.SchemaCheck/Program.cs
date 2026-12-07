using Microsoft.EntityFrameworkCore;
using Servis360.Web.Data;

var connection = Environment.GetEnvironmentVariable("ConnectionStrings__Servis360");
if (string.IsNullOrWhiteSpace(connection))
    throw new InvalidOperationException("ConnectionStrings__Servis360 ortam değişkenini ayarlayın.");

var options = new DbContextOptionsBuilder<ServisDbContext>().UseNpgsql(connection).Options;
await using var db = new ServisDbContext(options);

// Tam varlık projeksiyonu her tablonun eşlenen bütün sütunlarını PostgreSQL'den okur.
await CheckAsync(db.Customers);
await CheckAsync(db.Vehicles);
await CheckAsync(db.Employees);
await CheckAsync(db.Appointments);
await CheckAsync(db.ServiceTypes);
await CheckAsync(db.ServiceRecords);
await CheckAsync(db.ServiceDetails);
await CheckAsync(db.Payments);
Console.WriteLine("Sekiz EF Core eşlemesi PostgreSQL üzerinde doğrulandı.");

static async Task CheckAsync<TEntity>(DbSet<TEntity> table) where TEntity : class
{
    if ((await table.AsNoTracking().Take(1).ToListAsync()).Count == 0)
        throw new InvalidOperationException($"{typeof(TEntity).Name} için örnek satır bulunamadı.");

    Console.WriteLine(typeof(TEntity).Name);
}
