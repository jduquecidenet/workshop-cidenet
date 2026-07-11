using Application.Abstractions;

namespace Application.Maintenance;

/// <summary>
/// Rutina de retención (US-014-MNT): purga las entradas de auditoría más antiguas que el periodo
/// de retención. Los usuarios borrados NO se tocan: se conservan indefinidamente. Se invoca desde
/// un job programado (fuera del alcance de la app) o manualmente.
/// </summary>
public class RetentionService
{
    private readonly IMaintenanceRepository _maintenance;
    private readonly IClock _clock;

    public RetentionService(IMaintenanceRepository maintenance, IClock clock)
    {
        _maintenance = maintenance;
        _clock = clock;
    }

    public Task<int> PurgeExpiredAsync()
    {
        var cutoff = _clock.UtcNow - RetentionPolicy.AuditLogRetention;
        return _maintenance.PurgeAuditEntriesOlderThanAsync(cutoff);
    }
}
