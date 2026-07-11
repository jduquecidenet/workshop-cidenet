using Application.Abstractions;
using Application.Common;
using Domain.Users;

namespace Application.Auth;

/// <summary>
/// Cambio de contraseña del propio usuario. Cubre el cambio obligatorio de credenciales
/// temporales (US-017-AUTH): valida la contraseña actual, la confirmación y la política, y
/// al aplicar limpia el flag de cambio pendiente.
/// </summary>
public class ChangePasswordService
{
    private readonly IUserRepository _users;
    private readonly IPasswordHasher _hasher;

    public ChangePasswordService(IUserRepository users, IPasswordHasher hasher)
    {
        _users = users;
        _hasher = hasher;
    }

    public async Task ChangeAsync(Guid userId, string currentPassword, string newPassword, string confirmation)
    {
        var user = await _users.FindByIdAsync(userId)
            ?? throw new ValidationException("user", "Usuario no encontrado.");

        if (!_hasher.Verify(currentPassword, user.PasswordHash))
        {
            throw new ValidationException("currentPassword", "La contraseña actual no es correcta.");
        }

        if (!string.Equals(newPassword, confirmation, StringComparison.Ordinal))
        {
            throw new ValidationException("passwordConfirmation", "Las contraseñas no coinciden.");
        }

        if (!PasswordPolicy.HasMinLength(newPassword))
        {
            throw new ValidationException("password", $"La contraseña debe tener al menos {PasswordPolicy.MinLength} caracteres.");
        }

        if (PasswordPolicy.Evaluate(newPassword) < PasswordStrength.Secure)
        {
            throw new ValidationException("password", "La contraseña debe tener fortaleza \"Seguro\" o superior.");
        }

        user.ChangePassword(_hasher.Hash(newPassword));
        await _users.SaveChangesAsync();
    }
}
