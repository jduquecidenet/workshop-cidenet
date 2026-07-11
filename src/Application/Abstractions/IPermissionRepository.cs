using Domain.Permissions;
using Domain.Roles;

namespace Application.Abstractions;

public interface IPermissionRepository
{
    Task<IReadOnlyList<Permission>> GetAllAsync();

    Task<Permission?> FindAsync(RoleName role, Resource resource);

    Task SaveChangesAsync();
}
