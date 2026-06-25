namespace FleetMasterAI.SharedKernel.Domain;

public abstract class AuditableEntity<TId> : Entity<TId>
{
    public DateTimeOffset CreatedOnUtc { get; protected set; }
    public string? CreatedBy { get; protected set; }
    public DateTimeOffset? LastModifiedOnUtc { get; protected set; }
    public string? LastModifiedBy { get; protected set; }
}
