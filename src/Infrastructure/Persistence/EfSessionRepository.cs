using Application.Abstractions;
using Domain.Sessions;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Persistence;

public class EfSessionRepository : ISessionRepository
{
    private readonly AppDbContext _db;

    public EfSessionRepository(AppDbContext db)
    {
        _db = db;
    }

    public Task<Session?> FindByTokenAsync(Guid token) =>
        _db.Sessions.FirstOrDefaultAsync(s => s.Token == token);

    public async Task AddAsync(Session session) => await _db.Sessions.AddAsync(session);

    public async Task RemoveByUserAsync(Guid userId)
    {
        var existing = await _db.Sessions.Where(s => s.UserId == userId).ToListAsync();
        _db.Sessions.RemoveRange(existing);
    }

    public async Task RemoveAsync(Guid token)
    {
        var existing = await _db.Sessions.Where(s => s.Token == token).ToListAsync();
        _db.Sessions.RemoveRange(existing);
    }

    public Task SaveChangesAsync() => _db.SaveChangesAsync();
}
