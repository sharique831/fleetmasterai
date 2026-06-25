using FluentValidation;

namespace FleetMasterAI.Fleet.Application.Vehicles;

public sealed class RegisterVehicleCommandValidator : AbstractValidator<RegisterVehicleCommand>
{
    public RegisterVehicleCommandValidator()
    {
        RuleFor(command => command.RegistrationNumber).NotEmpty().MaximumLength(32);
        RuleFor(command => command.VehicleType).NotEmpty().MaximumLength(80);
    }
}
