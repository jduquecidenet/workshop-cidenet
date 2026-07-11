using Application.Abstractions;
using Domain.Auth;

namespace Application.Auth;

/// <summary>
/// Registra los intentos fallidos de login y decide el bloqueo temporal (US-013), usando un
/// reloj abstraído para que la ventana y el bloqueo sean deterministas en tests.
/// </summary>
public class LoginThrottleService
{
    private readonly ILoginThrottleRepository _throttles;
    private readonly IClock _clock;

    public LoginThrottleService(ILoginThrottleRepository throttles, IClock clock)
    {
        _throttles = throttles;
        _clock = clock;
    }

    public async Task<bool> IsLockedAsync(string key)
    {
        var throttle = await _throttles.FindByKeyAsync(key);
        return throttle is not null && throttle.IsLocked(_clock.UtcNow);
    }

    public async Task RegisterFailureAsync(string key)
    {
        var throttle = await _throttles.FindByKeyAsync(key);
        if (throttle is null)
        {
            throttle = new LoginThrottle(key);
            await _throttles.AddAsync(throttle);
        }

        throttle.RegisterFailure(_clock.UtcNow);
        await _throttles.SaveChangesAsync();
    }

    public async Task RegisterSuccessAsync(string key)
    {
        var throttle = await _throttles.FindByKeyAsync(key);
        if (throttle is not null)
        {
            throttle.Reset(_clock.UtcNow);
            await _throttles.SaveChangesAsync();
        }
    }
}
