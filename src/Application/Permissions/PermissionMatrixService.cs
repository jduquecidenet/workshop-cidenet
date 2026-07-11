using Application.Abstractions;
using Application.Common;
using Domain.Permissions;
using Domain.Roles;

namespace Application.Permissions;

/// <summary>
/// Consulta y edición de la matriz de permisos (US-005/US-006). La columna del rol Admin no es
/// editable desde la aplicación: el backend rechaza cualquier intento. Dejar un rol sin permisos
/// es válido.
/// </summary>
public class PermissionMatrixService
{
    private readonly IPermissionRepository _permissions;

    public PermissionMatrixService(IPermissionRepository permissions)
    {
        _permissions = permissions;
    }

    public async Task<IReadOnlyList<PermissionDto>> GetMatrixAsync()
    {
        var all = await _permissions.GetAllAsync();
        return all
            .OrderBy(p => p.Role)
            .ThenBy(p => p.Resource)
            .Select(PermissionDto.From)
            .ToList();
    }

    public async Task UpdateAsync(RoleName role, Resource resource, PermissionAction action, bool allowed)
    {
        if (role == RoleName.Admin)
        {
            throw new BusinessRuleException("Los permisos del rol Admin no se pueden editar desde la aplicación.");
        }

        var permission = await _permissions.FindAsync(role, resource)
            ?? throw new NotFoundException("No existe el permiso indicado.");

        permission.Set(action, allowed);
        await _permissions.SaveChangesAsync();
    }
}
