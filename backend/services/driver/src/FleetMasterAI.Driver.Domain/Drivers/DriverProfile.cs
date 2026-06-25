using FleetMasterAI.SharedKernel.Domain;

namespace FleetMasterAI.Driver.Domain.Drivers;

public sealed class DriverProfile : AuditableEntity<Guid>
{
    private DriverProfile() { }

    private DriverProfile(Guid id, string fullName, string licenseNumber, string phoneNumber)
    {
        Id = id;
        FullName = fullName;
        LicenseNumber = licenseNumber;
        PhoneNumber = phoneNumber;
        CreatedOnUtc = DateTimeOffset.UtcNow;
    }

    public string FullName { get; private set; } = string.Empty;
    public string LicenseNumber { get; private set; } = string.Empty;
    public string PhoneNumber { get; private set; } = string.Empty;
    public decimal Rating { get; private set; }

    public static DriverProfile Register(string fullName, string licenseNumber, string phoneNumber) => new(Guid.NewGuid(), fullName, licenseNumber, phoneNumber);
}
