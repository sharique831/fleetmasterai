using FleetMasterAI.SharedKernel.Domain;

namespace FleetMasterAI.Identity.Domain.Users;

public sealed class User : AuditableEntity<Guid>
{
    private readonly List<string> _roles = [];

    private User() { }

    private User(Guid id, string email, string displayName)
    {
        Id = id;
        Email = email;
        DisplayName = displayName;
        CreatedOnUtc = DateTimeOffset.UtcNow;
    }

    public string Email { get; private set; } = string.Empty;
    public string DisplayName { get; private set; } = string.Empty;
    public bool IsActive { get; private set; } = true;
    public IReadOnlyCollection<string> Roles => _roles.AsReadOnly();

    public static User Register(string email, string displayName) => new(Guid.NewGuid(), email, displayName);

    public void AssignRole(string role)
    {
        if (!_roles.Contains(role, StringComparer.OrdinalIgnoreCase))
        {
            _roles.Add(role);
        }
    }
}
