using Domain.Permissions;
using Domain.Roles;

namespace Application.Abstractions;

/// <summary>
/// Decide, según la matriz de permisos almacenada, si un rol puede ejecutar una acción sobre
/// un recurso. Es la fuente de verdad de la autorización server-side (US-010-SEC).
/// </summary>
public interface IPermissionService
{
    Task<bool> IsAllowedAsync(RoleName role, Resource resource, PermissionAction action);
}
