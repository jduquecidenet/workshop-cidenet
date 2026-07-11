using Domain.Common;
using Domain.Roles;

namespace Domain.Permissions;

/// <summary>
/// Permiso de un rol sobre un recurso, con las 4 acciones CRUD. Configurable para
/// Editor y Viewer (US-006); la fila del rol Admin no se edita desde la aplicación.
/// </summary>
public class Permission : Entity
{
    public RoleName Role { get; private set; }
    public Resource Resource { get; private set; }
    public bool CanCreate { get; private set; }
    public bool CanRead { get; private set; }
    public bool CanUpdate { get; private set; }
    public bool CanDelete { get; private set; }

    // EF
    private Permission()
    {
    }

    public Permission(RoleName role, Resource resource, bool canCreate, bool canRead, bool canUpdate, bool canDelete)
    {
        Role = role;
        Resource = resource;
        CanCreate = canCreate;
        CanRead = canRead;
        CanUpdate = canUpdate;
        CanDelete = canDelete;
    }

    /// <summary>Activa o desactiva una acción concreta de este permiso.</summary>
    public void Set(PermissionAction action, bool allowed)
    {
        switch (action)
        {
            case PermissionAction.Create:
                CanCreate = allowed;
                break;
            case PermissionAction.Read:
                CanRead = allowed;
                break;
            case PermissionAction.Update:
                CanUpdate = allowed;
                break;
            case PermissionAction.Delete:
                CanDelete = allowed;
                break;
        }
    }

    /// <summary>Indica si este permiso habilita la acción indicada.</summary>
    public bool IsAllowed(PermissionAction action) => action switch
    {
        PermissionAction.Create => CanCreate,
        PermissionAction.Read => CanRead,
        PermissionAction.Update => CanUpdate,
        PermissionAction.Delete => CanDelete,
        _ => false,
    };

    /// <summary>Permiso con las 4 acciones activas (CRUD completo).</summary>
    public static Permission Crud(RoleName role, Resource resource) =>
        new(role, resource, true, true, true, true);

    /// <summary>Permiso de solo lectura.</summary>
    public static Permission ReadOnly(RoleName role, Resource resource) =>
        new(role, resource, false, true, false, false);

    /// <summary>Sin ninguna acción permitida.</summary>
    public static Permission None(RoleName role, Resource resource) =>
        new(role, resource, false, false, false, false);
}
