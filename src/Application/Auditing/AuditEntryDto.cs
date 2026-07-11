using Domain.Auditing;

namespace Application.Auditing;

public class AuditEntryDto
{
    public Guid Id { get; init; }
    public Guid? ActorUserId { get; init; }
    public Guid? TargetUserId { get; init; }
    public string Action { get; init; } = string.Empty;
    public string? Details { get; init; }
    public DateTime Timestamp { get; init; }

    public static AuditEntryDto From(AuditEntry e) => new()
    {
        Id = e.Id,
        ActorUserId = e.ActorUserId,
        TargetUserId = e.TargetUserId,
        Action = e.Action,
        Details = e.Details,
        Timestamp = e.Timestamp,
    };
}
