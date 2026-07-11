using Domain.Auditing;

namespace Application.Abstractions;

/// <summary>Consulta de solo lectura del log de auditoría, con filtros opcionales (US-015).</summary>
public interface IAuditQuery
{
    Task<IReadOnlyList<AuditEntry>> QueryAsync(DateTime? from, DateTime? to, Guid? targetUserId);
}
