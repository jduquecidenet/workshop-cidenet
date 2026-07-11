using Application.Abstractions;
using Application.Common;
using Domain.Users;

namespace Application.Users;

/// <summary>
/// Reseteo de contraseña por Admin (US-018): asigna una contraseña temporal que el usuario
/// deberá cambiar en su próximo login. No aplica a la propia cuenta (el Admin usa su perfil),
/// valida la política de fortaleza y corta la sesión abierta del usuario.
/// </summary>
public class ResetPasswordService
{
    private readonly IUserRepository _users;
    private readonly IPasswordHasher _hasher;
    private readonly ISessionRepository _sessions;

    public ResetPasswordService(IUserRepository users, IPasswordHasher hasher, ISessionRepository sessions)
    {
        _users = users;
        _hasher = hasher;
        _sessions = sessions;
    }

    public async Task ResetAsync(Guid actingUserId, Guid targetUserId, string temporaryPassword)
    {
        if (targetUserId == actingUserId)
        {
            throw new BusinessRuleException("Usa tu propio perfil para cambiar tu contraseña.");
        }

        var user = await _users.FindByIdAsync(targetUserId)
            ?? throw new NotFoundException("El usuario no existe.");

        if (!PasswordPolicy.HasMinLength(temporaryPassword))
        {
            throw new ValidationException("password", $"La contraseña debe tener al menos {PasswordPolicy.MinLength} caracteres.");
        }

        if (PasswordPolicy.Evaluate(temporaryPassword) < PasswordStrength.Secure)
        {
            throw new ValidationException("password", "La contraseña debe tener fortaleza \"Seguro\" o superior.");
        }

        user.ResetPassword(_hasher.Hash(temporaryPassword));
        await _sessions.RemoveByUserAsync(user.Id);
        await _sessions.SaveChangesAsync();
        await _users.SaveChangesAsync();
    }
}
