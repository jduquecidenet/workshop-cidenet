using Domain.Roles;
using Domain.Users;

namespace Application.Users;

public class ListUsersQuery
{
    public string? Search { get; init; }
    public RoleName? Role { get; init; }
    public UserStatus? Status { get; init; }
    public int Page { get; init; } = 1;
}
