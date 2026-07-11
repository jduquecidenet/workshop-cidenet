using Application.Abstractions;
using Domain.Permissions;
using Domain.Roles;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Persistence;

public class EfPermissionRepository : IPermissionRepository
{
    private readonly AppDbContext _db;

    public EfPermissionRepository(AppDbContext db)
    {
        _db = db;
    }

    public async Task<IReadOnlyList<Permission>> GetAllAsync() =>
        await _db.Permissions.ToListAsync();

    public Task<Permission?> FindAsync(RoleName role, Resource resource) =>
        _db.Permissions.FirstOrDefaultAsync(p => p.Role == role && p.Resource == resource);

    public Task SaveChangesAsync() => _db.SaveChangesAsync();
}
