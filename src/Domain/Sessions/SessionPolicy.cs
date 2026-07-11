namespace Domain.Sessions;

/// <summary>Política de sesión: expira tras 15 minutos de inactividad (decisión del discovery).</summary>
public static class SessionPolicy
{
    public static readonly TimeSpan InactivityTimeout = TimeSpan.FromMinutes(15);
}
