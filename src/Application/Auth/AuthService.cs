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
    public const string AccountLockedMessage = "Cuenta bloqueada temporalmente por varios intentos fallidos. Intenta más tarde.";

    private readonly IUserRepository _users;
    private readonly IPasswordHasher _hasher;
    private readonly SessionService _sessions;
    private readonly LoginThrottleService _throttle;

    public AuthService(IUserRepository users, IPasswordHasher hasher, SessionService sessions, LoginThrottleService throttle)
    {
        _users = users;
        _hasher = hasher;
        _sessions = sessions;
        _throttle = throttle;
    }

    public async Task<AuthResult> LoginAsync(string email, string password)
    {
        var normalized = User.NormalizeEmail(email);

        // Bloqueo temporal: se rechaza aunque las credenciales sean correctas (US-013).
        if (await _throttle.IsLockedAsync(normalized))
        {
            return AuthResult.LockedOut(AccountLockedMessage);
        }

        var user = await _users.FindByEmailAsync(normalized);

        if (user is null
            || user.Status != UserStatus.Active
            || !_hasher.Verify(password, user.PasswordHash))
        {
            await _throttle.RegisterFailureAsync(normalized);
            return AuthResult.Fail(InvalidCredentialsMessage);
        }

        await _throttle.RegisterSuccessAsync(normalized);
        var session = await _sessions.CreateAsync(user.Id);
        return AuthResult.Ok(session.Token, user.Id, user.Role.Name, user.MustChangePassword);
    }
}
