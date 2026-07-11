using Application.Abstractions;
using Domain.Sessions;

namespace Application.Auth;

/// <summary>
/// Gestiona el ciclo de vida de las sesiones: creación (con sesión única), validación con
/// expiración por inactividad y renovación deslizante, y cierre (logout).
/// </summary>
public class SessionService
{
    private readonly ISessionRepository _sessions;
    private readonly IClock _clock;

    public SessionService(ISessionRepository sessions, IClock clock)
    {
        _sessions = sessions;
        _clock = clock;
    }

    /// <summary>Crea una sesión nueva para el usuario, invalidando cualquier sesión previa suya.</summary>
    public async Task<Session> CreateAsync(Guid userId)
    {
        await _sessions.RemoveByUserAsync(userId);
        var session = new Session(userId, _clock.UtcNow);
        await _sessions.AddAsync(session);
        await _sessions.SaveChangesAsync();
        return session;
    }

    /// <summary>
    /// Valida un token: si la sesión expiró por inactividad la elimina y devuelve null; si sigue
    /// viva, renueva su marca de actividad (ventana deslizante) y la devuelve.
    /// </summary>
    public async Task<Session?> ValidateAsync(Guid token)
    {
        var session = await _sessions.FindByTokenAsync(token);
        if (session is null)
        {
            return null;
        }

        if (session.IsExpired(_clock.UtcNow, SessionPolicy.InactivityTimeout))
        {
            await _sessions.RemoveAsync(token);
            await _sessions.SaveChangesAsync();
            return null;
        }

        session.RefreshActivity(_clock.UtcNow);
        await _sessions.SaveChangesAsync();
        return session;
    }

    public async Task LogoutAsync(Guid token)
    {
        await _sessions.RemoveAsync(token);
        await _sessions.SaveChangesAsync();
    }
}
