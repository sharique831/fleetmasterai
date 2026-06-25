using FleetMasterAI.SharedKernel.Domain;

namespace FleetMasterAI.Fleet.Domain.Vehicles;

public sealed class Vehicle : AuditableEntity<Guid>
{
    private Vehicle() { }

    private Vehicle(Guid id, string registrationNumber, string vehicleType)
    {
        Id = id;
        RegistrationNumber = registrationNumber;
        VehicleType = vehicleType;
        CreatedOnUtc = DateTimeOffset.UtcNow;
    }

    public string RegistrationNumber { get; private set; } = string.Empty;
    public string VehicleType { get; private set; } = string.Empty;
    public DateOnly? InsuranceValidUntil { get; private set; }
    public DateOnly? PermitValidUntil { get; private set; }
    public DateOnly? FitnessValidUntil { get; private set; }

    public static Vehicle Register(string registrationNumber, string vehicleType) => new(Guid.NewGuid(), registrationNumber, vehicleType);
}
