using Domain.Common;

namespace Domain.Roles;

/// <summary>
/// Rol del sistema. Dato de referencia fijo: los 3 roles base (Admin/Editor/Viewer)
/// se crean por seed y no se pueden crear ni eliminar desde la aplicación (US-012-AUD).
/// </summary>
public class Role : Entity
{
    public RoleName Name { get; private set; }

    // EF
    private Role()
    {
    }

    public Role(RoleName name)
    {
        Name = name;
    }
}
