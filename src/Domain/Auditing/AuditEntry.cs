using Domain.Common;

namespace Domain.Auditing;

/// <summary>
/// Entrada del log de auditoría (US-011-AUD). Registra quién hizo qué y cuándo. Es de solo
/// agregado: no hay forma de editarla ni borrarla desde la aplicación.
/// </summary>
public class AuditEntry : Entity
{
    public Guid? ActorUserId { get; private set; }
    public Guid? TargetUserId { get; private set; }
    public string Action { get; private set; } = string.Empty;
    public string? Details { get; private set; }
    public DateTime Timestamp { get; private set; }

    // EF
    private AuditEntry()
    {
    }

    public AuditEntry(Guid? actorUserId, Guid? targetUserId, string action, string? details, DateTime timestamp)
    {
        ActorUserId = actorUserId;
        TargetUserId = targetUserId;
        Action = action;
        Details = details;
        Timestamp = timestamp;
    }
}
