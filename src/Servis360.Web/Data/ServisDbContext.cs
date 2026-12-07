using Microsoft.EntityFrameworkCore;
using Servis360.Web.Models;

namespace Servis360.Web.Data;

public sealed class ServisDbContext(DbContextOptions<ServisDbContext> options) : DbContext(options)
{
    public DbSet<Customer> Customers => Set<Customer>();
    public DbSet<Vehicle> Vehicles => Set<Vehicle>();
    public DbSet<Employee> Employees => Set<Employee>();
    public DbSet<Appointment> Appointments => Set<Appointment>();
    public DbSet<ServiceType> ServiceTypes => Set<ServiceType>();
    public DbSet<ServiceRecord> ServiceRecords => Set<ServiceRecord>();
    public DbSet<ServiceDetail> ServiceDetails => Set<ServiceDetail>();
    public DbSet<Payment> Payments => Set<Payment>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // PostgreSQL tablosu, sütun adları ve kimlik stratejisi SQL şemasıyla eşleşir.
        modelBuilder.HasDefaultSchema("servis360");

        modelBuilder.Entity<Customer>(e =>
        {
            e.ToTable("customers");
            e.Property(x => x.Id).HasColumnName("id").UseIdentityAlwaysColumn();
            e.Property(x => x.FirstName).HasColumnName("first_name").HasMaxLength(100);
            e.Property(x => x.LastName).HasColumnName("last_name").HasMaxLength(100);
            e.Property(x => x.Email).HasColumnName("email").HasMaxLength(254);
            e.Property(x => x.Phone).HasColumnName("phone").HasMaxLength(30);
        });

        modelBuilder.Entity<Vehicle>(e =>
        {
            e.ToTable("vehicles");
            e.Property(x => x.Id).HasColumnName("id").UseIdentityAlwaysColumn();
            e.Property(x => x.CustomerId).HasColumnName("customer_id");
            e.Property(x => x.LicensePlate).HasColumnName("license_plate").HasMaxLength(15);
            e.Property(x => x.Make).HasColumnName("make").HasMaxLength(100);
            e.Property(x => x.Model).HasColumnName("model").HasMaxLength(100);
            e.Property(x => x.ModelYear).HasColumnName("model_year").HasColumnType("smallint");
            e.HasOne(x => x.Customer).WithMany(x => x.Vehicles).HasForeignKey(x => x.CustomerId).OnDelete(DeleteBehavior.Restrict);
            e.HasIndex(x => x.LicensePlate).IsUnique();
        });

        modelBuilder.Entity<Employee>(e =>
        {
            e.ToTable("employees");
            e.Property(x => x.Id).HasColumnName("id").UseIdentityAlwaysColumn();
            e.Property(x => x.FirstName).HasColumnName("first_name").HasMaxLength(100);
            e.Property(x => x.LastName).HasColumnName("last_name").HasMaxLength(100);
            e.Property(x => x.EmployeeCode).HasColumnName("employee_code").HasMaxLength(30);
            e.Property(x => x.IsActive).HasColumnName("is_active");
            e.Property(x => x.IsActive).HasDefaultValue(true);
            e.HasIndex(x => x.EmployeeCode).IsUnique();
        });

        modelBuilder.Entity<Appointment>(e =>
        {
            e.ToTable("appointments");
            e.Property(x => x.Id).HasColumnName("id").UseIdentityAlwaysColumn();
            e.Property(x => x.VehicleId).HasColumnName("vehicle_id");
            e.Property(x => x.EmployeeId).HasColumnName("employee_id");
            e.Property(x => x.StartsAt).HasColumnName("starts_at").HasColumnType("timestamptz");
            e.Property(x => x.EndsAt).HasColumnName("ends_at").HasColumnType("timestamptz");
            e.Property(x => x.Status).HasColumnName("status").HasMaxLength(20);
            e.Property(x => x.Notes).HasColumnName("notes");
            e.HasOne<Vehicle>().WithMany(x => x.Appointments).HasForeignKey(x => x.VehicleId).OnDelete(DeleteBehavior.Restrict);
            e.HasOne<Employee>().WithMany().HasForeignKey(x => x.EmployeeId).OnDelete(DeleteBehavior.Restrict);
            e.Property(x => x.Status).HasDefaultValue("scheduled");
        });

        modelBuilder.Entity<ServiceType>(e =>
        {
            e.ToTable("service_types");
            e.Property(x => x.Id).HasColumnName("id").UseIdentityAlwaysColumn();
            e.Property(x => x.Name).HasColumnName("name").HasMaxLength(120);
            e.Property(x => x.CurrentUnitPrice).HasColumnName("current_unit_price").HasPrecision(12, 2);
            e.HasIndex(x => x.Name).IsUnique();
        });

        modelBuilder.Entity<ServiceRecord>(e =>
        {
            e.ToTable("service_records");
            e.Property(x => x.Id).HasColumnName("id").UseIdentityAlwaysColumn();
            e.Property(x => x.AppointmentId).HasColumnName("appointment_id");
            e.Property(x => x.CompletedAt).HasColumnName("completed_at").HasColumnType("timestamptz");
            e.Property(x => x.Notes).HasColumnName("notes");
            e.HasOne<Appointment>().WithOne().HasForeignKey<ServiceRecord>(x => x.AppointmentId).OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<ServiceDetail>(e =>
        {
            e.ToTable("service_details");
            e.Property(x => x.Id).HasColumnName("id").UseIdentityAlwaysColumn();
            e.Property(x => x.ServiceRecordId).HasColumnName("service_record_id");
            e.Property(x => x.ServiceTypeId).HasColumnName("service_type_id");
            e.Property(x => x.Quantity).HasColumnName("quantity");
            e.Property(x => x.UnitPrice).HasColumnName("unit_price").HasPrecision(12, 2);
            e.HasOne<ServiceRecord>().WithMany().HasForeignKey(x => x.ServiceRecordId).OnDelete(DeleteBehavior.Restrict);
            e.HasOne<ServiceType>().WithMany().HasForeignKey(x => x.ServiceTypeId).OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<Payment>(e =>
        {
            e.ToTable("payments");
            e.Property(x => x.Id).HasColumnName("id").UseIdentityAlwaysColumn();
            e.Property(x => x.ServiceRecordId).HasColumnName("service_record_id");
            e.Property(x => x.PaidAt).HasColumnName("paid_at").HasColumnType("timestamptz");
            e.Property(x => x.Amount).HasColumnName("amount").HasPrecision(12, 2);
            e.Property(x => x.Method).HasColumnName("method").HasMaxLength(20);
            e.HasOne<ServiceRecord>().WithMany().HasForeignKey(x => x.ServiceRecordId).OnDelete(DeleteBehavior.Restrict);
            e.Property(x => x.PaidAt).HasDefaultValueSql("CURRENT_TIMESTAMP");
        });
    }
}
