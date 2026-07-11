using Domain.Common;
using Domain.Roles;

namespace Domain.Users;

/// <summary>
/// Cuenta de usuario del sistema. Entidad rica: sus invariantes viven aquí, no en
/// servicios sueltos. En esta iteración solo se cubre lo necesario para el seed y el
/// modelo base; las reglas de creación/edición se añaden en iteraciones posteriores.
/// </summary>
public class User : Entity
{
    public string Email { get; private set; } = string.Empty;
    public string PasswordHash { get; private set; } = string.Empty;
    public bool MustChangePassword { get; private set; }
    public UserStatus Status { get; private set; } = UserStatus.Active;

    public Guid RoleId { get; private set; }
    public Role Role { get; private set; } = null!;

    // EF
    private User()
    {
    }

    private User(string email, string passwordHash, Role role, bool mustChangePassword)
    {
        Email = email;
        PasswordHash = passwordHash;
        Role = role;
        RoleId = role.Id;
        MustChangePassword = mustChangePassword;
        Status = UserStatus.Active;
    }

    /// <summary>
    /// Crea un usuario activo. El email se normaliza (trim + minúsculas) — la unicidad
    /// y demás validaciones se aplican en la capa de aplicación en iteraciones siguientes.
    /// </summary>
    public static User Create(string email, string passwordHash, Role role, bool mustChangePassword = false)
    {
        return new User(NormalizeEmail(email), passwordHash, role, mustChangePassword);
    }

    public static string NormalizeEmail(string email) =>
        (email ?? string.Empty).Trim().ToLowerInvariant();
}
