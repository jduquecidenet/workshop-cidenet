using Domain.Permissions;
using Domain.Roles;

namespace Application.Permissions;

public class PermissionDto
{
    public RoleName Role { get; init; }
    public Resource Resource { get; init; }
    public bool CanCreate { get; init; }
    public bool CanRead { get; init; }
    public bool CanUpdate { get; init; }
    public bool CanDelete { get; init; }

    public static PermissionDto From(Permission p) => new()
    {
        Role = p.Role,
        Resource = p.Resource,
        CanCreate = p.CanCreate,
        CanRead = p.CanRead,
        CanUpdate = p.CanUpdate,
        CanDelete = p.CanDelete,
    };
}
