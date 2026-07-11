using Application.Abstractions;

namespace Application.Auditing;

/// <summary>Reporte del log de auditoría (US-015). Solo lectura; el acceso (solo Admin) se controla en el endpoint.</summary>
public class AuditReportService
{
    private readonly IAuditQuery _audit;

    public AuditReportService(IAuditQuery audit)
    {
        _audit = audit;
    }

    public async Task<IReadOnlyList<AuditEntryDto>> GetAsync(DateTime? from, DateTime? to, Guid? targetUserId)
    {
        var entries = await _audit.QueryAsync(from, to, targetUserId);
        return entries.Select(AuditEntryDto.From).ToList();
    }
}
