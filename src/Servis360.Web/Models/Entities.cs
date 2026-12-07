namespace Servis360.Web.Models;

public sealed class Customer
{
    public long Id { get; set; }
    public string FirstName { get; set; } = "";
    public string LastName { get; set; } = "";
    public string? Email { get; set; }
    public string? Phone { get; set; }
    public ICollection<Vehicle> Vehicles { get; } = [];
}

public sealed class Vehicle
{
    public long Id { get; set; }
    public long CustomerId { get; set; }
    public Customer Customer { get; set; } = null!;
    public string LicensePlate { get; set; } = "";
    public string Make { get; set; } = "";
    public string Model { get; set; } = "";
    public short ModelYear { get; set; }
    public ICollection<Appointment> Appointments { get; } = [];
}

public sealed class Employee
{
    public long Id { get; set; }
    public string FirstName { get; set; } = "";
    public string LastName { get; set; } = "";
    public string EmployeeCode { get; set; } = "";
    public bool IsActive { get; set; } = true;
}

public sealed class Appointment
{
    public long Id { get; set; }
    public long VehicleId { get; set; }
    public long EmployeeId { get; set; }
    public DateTime StartsAt { get; set; }
    public DateTime EndsAt { get; set; }
    public string Status { get; set; } = "scheduled";
    public string? Notes { get; set; }
}

public sealed class ServiceType
{
    public long Id { get; set; }
    public string Name { get; set; } = "";
    public decimal CurrentUnitPrice { get; set; }
}

public sealed class ServiceRecord
{
    public long Id { get; set; }
    public long AppointmentId { get; set; }
    public DateTime CompletedAt { get; set; }
    public string? Notes { get; set; }
}

public sealed class ServiceDetail
{
    public long Id { get; set; }
    public long ServiceRecordId { get; set; }
    public long ServiceTypeId { get; set; }
    public int Quantity { get; set; }
    public decimal UnitPrice { get; set; }
}

public sealed class Payment
{
    public long Id { get; set; }
    public long ServiceRecordId { get; set; }
    public DateTime PaidAt { get; set; }
    public decimal Amount { get; set; }
    public string Method { get; set; } = "";
}
