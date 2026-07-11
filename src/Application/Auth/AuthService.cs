using Application.Abstractions;
using Domain.Users;

namespace Application.Auth;

/// <summary>
/// Caso de uso de autenticación (US-017-AUTH). Verifica credenciales, exige que la cuenta
/// esté activa (US-008-USR) y crea la sesión. Ante cualquier fallo devuelve un mensaje
/// genérico que no revela si el email existe ni cuál dato falló.
/// </summary>
public class AuthService
{
    public const string InvalidCredentialsMessage = "Email o contraseña incorrectos.";

    private readonly IUserRepository _users;
    private readonly IPasswordHasher _hasher;
    private readonly SessionService _sessions;

    public AuthService(IUserRepository users, IPasswordHasher hasher, SessionService sessions)
    {
        _users = users;
        _hasher = hasher;
        _sessions = sessions;
    }

    public async Task<AuthResult> LoginAsync(string email, string password)
    {
        var normalized = User.NormalizeEmail(email);
        var user = await _users.FindByEmailAsync(normalized);

        if (user is null
            || user.Status != UserStatus.Active
            || !_hasher.Verify(password, user.PasswordHash))
        {
            return AuthResult.Fail(InvalidCredentialsMessage);
        }

        var session = await _sessions.CreateAsync(user.Id);
        return AuthResult.Ok(session.Token, user.Id, user.Role.Name, user.MustChangePassword);
    }
}
