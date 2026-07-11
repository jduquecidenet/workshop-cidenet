namespace Domain.Auditing;

/// <summary>Nombres de las acciones auditadas.</summary>
public static class AuditActions
{
    public const string UserCreated = "UserCreated";
    public const string UserUpdated = "UserUpdated";
    public const string UserStatusChanged = "UserStatusChanged";
    public const string UserDeleted = "UserDeleted";
    public const string PasswordReset = "PasswordReset";
    public const string PermissionChanged = "PermissionChanged";
}
