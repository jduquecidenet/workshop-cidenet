namespace Application.Maintenance;

/// <summary>Política de retención (US-014-MNT): los logs se conservan 12 meses.</summary>
public static class RetentionPolicy
{
    public static readonly TimeSpan AuditLogRetention = TimeSpan.FromDays(365);
}
