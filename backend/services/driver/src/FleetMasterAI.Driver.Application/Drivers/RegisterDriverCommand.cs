using MediatR;

namespace FleetMasterAI.Driver.Application.Drivers;

public sealed record RegisterDriverCommand(string FullName, string LicenseNumber, string PhoneNumber) : IRequest<Guid>;
