using Domain.Auth;

namespace Application.Abstractions;

public interface ILoginThrottleRepository
{
    Task<LoginThrottle?> FindByKeyAsync(string key);

    Task AddAsync(LoginThrottle throttle);

    Task SaveChangesAsync();
}
