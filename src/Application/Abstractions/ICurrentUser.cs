using Domain.Roles;

namespace Application.Abstractions;

/// <summary>Usuario autenticado en la petición actual (resuelto desde la cookie de sesión).</summary>
public interface ICurrentUser
{
    bool IsAuthenticated { get; }
    Guid UserId { get; }
    RoleName Role { get; }
    bool MustChangePassword { get; }
    Guid SessionToken { get; }
}
