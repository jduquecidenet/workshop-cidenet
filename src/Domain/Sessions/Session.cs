using Domain.Common;

namespace Domain.Sessions;

/// <summary>
/// Sesión de usuario. La identidad viaja en una cookie con este <see cref="Token"/>.
/// Expira por inactividad: <see cref="LastActivityAt"/> se renueva con cada acción y la
/// sesión caduca si pasa <see cref="SessionPolicy.InactivityTimeout"/> sin actividad.
/// </summary>
public class Session : Entity
{
    public Guid Token { get; private set; } = Guid.NewGuid();
    public Guid UserId { get; private set; }
    public DateTime LastActivityAt { get; private set; }

    // EF
    private Session()
    {
    }

    public Session(Guid userId, DateTime now)
    {
        UserId = userId;
        LastActivityAt = now;
    }

    public bool IsExpired(DateTime now, TimeSpan inactivityTimeout) =>
        now - LastActivityAt > inactivityTimeout;

    public void RefreshActivity(DateTime now)
    {
        LastActivityAt = now;
        UpdatedAt = now;
    }
}
