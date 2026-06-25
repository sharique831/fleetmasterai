using FluentValidation;

namespace FleetMasterAI.Identity.Application.Users;

public sealed class RegisterUserCommandValidator : AbstractValidator<RegisterUserCommand>
{
    public RegisterUserCommandValidator()
    {
        RuleFor(command => command.Email).NotEmpty().EmailAddress();
        RuleFor(command => command.DisplayName).NotEmpty().MaximumLength(160);
        RuleFor(command => command.Password).NotEmpty().MinimumLength(12);
    }
}
