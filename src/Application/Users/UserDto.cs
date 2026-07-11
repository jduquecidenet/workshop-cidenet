using Domain.Roles;
using Domain.Users;

namespace Application.Users;

/// <summary>
/// Representación de un usuario para las respuestas del API. Nunca incluye la contraseña
/// ni su hash (US-009-SEC).
/// </summary>
public class UserDto
{
    public Guid Id { get; init; }
    public string FirstName { get; init; } = string.Empty;
    public string? SecondName { get; init; }
    public string LastName { get; init; } = string.Empty;
    public string Email { get; init; } = string.Empty;
    public RoleName Role { get; init; }
    public UserStatus Status { get; init; }

    public static UserDto From(User user) => new()
    {
        Id = user.Id,
        FirstName = user.FirstName,
        SecondName = user.SecondName,
        LastName = user.LastName,
        Email = user.Email,
        Role = user.Role.Name,
        Status = user.Status,
    };
}
