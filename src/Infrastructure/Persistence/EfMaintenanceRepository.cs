using Application.Abstractions;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Persistence;

public class EfMaintenanceRepository : IMaintenanceRepository
{
    private readonly AppDbContext _db;

    public EfMaintenanceRepository(AppDbContext db)
    {
        _db = db;
    }

    public async Task<int> PurgeAuditEntriesOlderThanAsync(DateTime cutoff)
    {
        var expired = await _db.AuditEntries.Where(e => e.Timestamp < cutoff).ToListAsync();
        _db.AuditEntries.RemoveRange(expired);
        await _db.SaveChangesAsync();
        return expired.Count;
    }
}
