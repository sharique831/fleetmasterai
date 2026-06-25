using FluentValidation;

namespace FleetMasterAI.Driver.Application.Drivers;

public sealed class RegisterDriverCommandValidator : AbstractValidator<RegisterDriverCommand>
{
    public RegisterDriverCommandValidator()
    {
        RuleFor(command => command.FullName).NotEmpty().MaximumLength(160);
        RuleFor(command => command.LicenseNumber).NotEmpty().MaximumLength(64);
        RuleFor(command => command.PhoneNumber).NotEmpty().MaximumLength(32);
    }
}
