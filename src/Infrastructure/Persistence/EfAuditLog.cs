using Application.Abstractions;
using Domain.Auditing;

namespace Infrastructure.Persistence;

public class EfAuditLog : IAuditLog
{
    private readonly AppDbContext _db;
    private readonly IClock _clock;

    public EfAuditLog(AppDbContext db, IClock clock)
    {
        _db = db;
        _clock = clock;
    }

    public async Task RecordAsync(Guid? actorUserId, Guid? targetUserId, string action, string? details = null)
    {
        var entry = new AuditEntry(actorUserId, targetUserId, action, details, _clock.UtcNow);
        await _db.AuditEntries.AddAsync(entry);
        await _db.SaveChangesAsync();
    }
}
