using MediatR;

namespace FleetMasterAI.Fleet.Application.Vehicles;

public sealed record RegisterVehicleCommand(string RegistrationNumber, string VehicleType) : IRequest<Guid>;
