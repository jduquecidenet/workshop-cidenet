using Application.Abstractions;
using Domain.Auth;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Persistence;

public class EfLoginThrottleRepository : ILoginThrottleRepository
{
    private readonly AppDbContext _db;

    public EfLoginThrottleRepository(AppDbContext db)
    {
        _db = db;
    }

    public Task<LoginThrottle?> FindByKeyAsync(string key) =>
        _db.LoginThrottles.FirstOrDefaultAsync(t => t.Key == key);

    public async Task AddAsync(LoginThrottle throttle) => await _db.LoginThrottles.AddAsync(throttle);

    public Task SaveChangesAsync() => _db.SaveChangesAsync();
}
