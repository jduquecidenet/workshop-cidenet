using Application.Abstractions;
using Domain.Permissions;
using Domain.Roles;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Persistence;

public class EfPermissionService : IPermissionService
{
    private readonly AppDbContext _db;

    public EfPermissionService(AppDbContext db)
    {
        _db = db;
    }

    public async Task<bool> IsAllowedAsync(RoleName role, Resource resource, PermissionAction action)
    {
        var permission = await _db.Permissions
            .FirstOrDefaultAsync(p => p.Role == role && p.Resource == resource);

        return permission is not null && permission.IsAllowed(action);
    }
}
