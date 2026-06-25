using MediatR;

namespace FleetMasterAI.Identity.Application.Users;

public sealed record RegisterUserCommand(string Email, string DisplayName, string Password) : IRequest<Guid>;
