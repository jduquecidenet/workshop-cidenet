using Domain.Roles;

namespace Application.Auth;

/// <summary>Resultado de un intento de login.</summary>
public record AuthResult
{
    public bool Succeeded { get; init; }
    public Guid? SessionToken { get; init; }
    public Guid? UserId { get; init; }
    public RoleName? Role { get; init; }
    public bool MustChangePassword { get; init; }
    public bool Locked { get; init; }
    public string? Error { get; init; }

    public static AuthResult Fail(string error) => new() { Succeeded = false, Error = error };

    public static AuthResult LockedOut(string error) => new() { Succeeded = false, Locked = true, Error = error };

    public static AuthResult Ok(Guid sessionToken, Guid userId, RoleName role, bool mustChangePassword) => new()
    {
        Succeeded = true,
        SessionToken = sessionToken,
        UserId = userId,
        Role = role,
        MustChangePassword = mustChangePassword,
    };
}
