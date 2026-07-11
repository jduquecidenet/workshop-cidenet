using Application.Abstractions;
using Domain.Roles;

namespace Api.Security;

/// <summary>
/// Estado del usuario autenticado en la petición actual. Lo puebla
/// <see cref="SessionAuthenticationMiddleware"/> tras validar la cookie de sesión.
/// Es un servicio scoped (una instancia por petición).
/// </summary>
public class CurrentUser : ICurrentUser
{
    public bool IsAuthenticated { get; private set; }
    public Guid UserId { get; private set; }
    public RoleName Role { get; private set; }
    public bool MustChangePassword { get; private set; }
    public Guid SessionToken { get; private set; }

    public void SignIn(Guid userId, RoleName role, bool mustChangePassword, Guid sessionToken)
    {
        IsAuthenticated = true;
        UserId = userId;
        Role = role;
        MustChangePassword = mustChangePassword;
        SessionToken = sessionToken;
    }
}
