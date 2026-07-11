using Application.Abstractions;
using Domain.Auditing;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Persistence;

public class EfAuditQuery : IAuditQuery
{
    private readonly AppDbContext _db;

    public EfAuditQuery(AppDbContext db)
    {
        _db = db;
    }

    public async Task<IReadOnlyList<AuditEntry>> QueryAsync(DateTime? from, DateTime? to, Guid? targetUserId)
    {
        var query = _db.AuditEntries.AsQueryable();

        if (from.HasValue)
        {
            query = query.Where(e => e.Timestamp >= from.Value);
        }

        if (to.HasValue)
        {
            query = query.Where(e => e.Timestamp <= to.Value);
        }

        if (targetUserId.HasValue)
        {
            query = query.Where(e => e.TargetUserId == targetUserId.Value);
        }

        return await query.OrderByDescending(e => e.Timestamp).ToListAsync();
    }
}
