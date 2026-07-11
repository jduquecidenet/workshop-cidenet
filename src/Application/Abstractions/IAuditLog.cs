namespace Application.Abstractions;

/// <summary>Registra entradas en el log de auditoría (US-011-AUD). Solo agrega, nunca modifica.</summary>
public interface IAuditLog
{
    Task RecordAsync(Guid? actorUserId, Guid? targetUserId, string action, string? details = null);
}
