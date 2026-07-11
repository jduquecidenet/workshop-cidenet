using Domain.Common;

namespace Domain.Auth;

/// <summary>
/// Control de intentos fallidos de login para una clave (el email normalizado). Acumula fallos
/// dentro de una ventana y, superado el umbral, fija un bloqueo temporal.
/// </summary>
public class LoginThrottle : Entity
{
    public string Key { get; private set; } = string.Empty;
    public int FailedCount { get; private set; }
    public DateTime WindowStartAt { get; private set; }
    public DateTime? LockedUntil { get; private set; }

    // EF
    private LoginThrottle()
    {
    }

    public LoginThrottle(string key)
    {
        Key = key;
    }

    public bool IsLocked(DateTime now) => LockedUntil.HasValue && LockedUntil.Value > now;

    public void RegisterFailure(DateTime now)
    {
        if (FailedCount == 0 || now - WindowStartAt > LoginThrottlePolicy.FailureWindow)
        {
            WindowStartAt = now;
            FailedCount = 1;
        }
        else
        {
            FailedCount++;
        }

        if (FailedCount >= LoginThrottlePolicy.MaxFailedAttempts)
        {
            LockedUntil = now + LoginThrottlePolicy.LockoutDuration;
        }

        Touch(now);
    }

    public void Reset(DateTime now)
    {
        FailedCount = 0;
        LockedUntil = null;
        Touch(now);
    }

    private void Touch(DateTime now) => UpdatedAt = now;
}
