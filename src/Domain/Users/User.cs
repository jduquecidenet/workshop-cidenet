using Domain.Common;
using Domain.Roles;

namespace Domain.Users;

/// <summary>
/// Cuenta de usuario del sistema. Entidad rica: sus invariantes y transiciones de estado
/// viven aquí, no en servicios sueltos. Las validaciones de entrada (formato de email,
/// caracteres de nombre, política de contraseña) se aplican en la capa de aplicación
/// usando las reglas del dominio antes de construir/mutar la entidad.
/// </summary>
public class User : Entity
{
    public string FirstName { get; private set; } = string.Empty;
    public string? SecondName { get; private set; }
    public string LastName { get; private set; } = string.Empty;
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

    private User(
        string firstName,
        string? secondName,
        string lastName,
        string email,
        string passwordHash,
        Role role,
        bool mustChangePassword)
    {
        FirstName = firstName;
        SecondName = secondName;
        LastName = lastName;
        Email = email;
        PasswordHash = passwordHash;
        Role = role;
        RoleId = role.Id;
        MustChangePassword = mustChangePassword;
        Status = UserStatus.Active;
    }

    /// <summary>
    /// Crea un usuario activo. El email se normaliza (trim + minúsculas). Los nombres son
    /// opcionales en la firma para el seed/tests, pero la capa de aplicación siempre los valida.
    /// </summary>
    public static User Create(
        string email,
        string passwordHash,
        Role role,
        string firstName = "",
        string? secondName = null,
        string lastName = "",
        bool mustChangePassword = false)
    {
        return new User(firstName, secondName, lastName, NormalizeEmail(email), passwordHash, role, mustChangePassword);
    }

    /// <summary>
    /// Reactiva un usuario en estado borrado: actualiza su información y su rol, y lo deja activo.
    /// </summary>
    public void Reactivate(string firstName, string? secondName, string lastName, string passwordHash, Role role)
    {
        FirstName = firstName;
        SecondName = secondName;
        LastName = lastName;
        PasswordHash = passwordHash;
        Role = role;
        RoleId = role.Id;
        Status = UserStatus.Active;
        MustChangePassword = false;
        Touch();
    }

    /// <summary>Actualiza los datos de perfil (no el rol, ni la contraseña, ni el estado).</summary>
    public void UpdateProfile(string firstName, string? secondName, string lastName, string normalizedEmail)
    {
        FirstName = firstName;
        SecondName = secondName;
        LastName = lastName;
        Email = normalizedEmail;
        Touch();
    }

    /// <summary>Cambia la contraseña y limpia el flag de cambio obligatorio (US-017-AUTH).</summary>
    public void ChangePassword(string newPasswordHash)
    {
        PasswordHash = newPasswordHash;
        MustChangePassword = false;
        Touch();
    }

    /// <summary>
    /// Asigna una contraseña temporal (reseteo por Admin, US-018): deja el flag de cambio
    /// obligatorio activo para forzar el cambio en el próximo login.
    /// </summary>
    public void ResetPassword(string temporaryPasswordHash)
    {
        PasswordHash = temporaryPasswordHash;
        MustChangePassword = true;
        Touch();
    }

    public void Activate()
    {
        Status = UserStatus.Active;
        Touch();
    }

    public void Deactivate()
    {
        Status = UserStatus.Inactive;
        Touch();
    }

    public void Delete()
    {
        Status = UserStatus.Deleted;
        Touch();
    }

    public static string NormalizeEmail(string email) =>
        (email ?? string.Empty).Trim().ToLowerInvariant();

    private void Touch() => UpdatedAt = DateTime.UtcNow;
}
