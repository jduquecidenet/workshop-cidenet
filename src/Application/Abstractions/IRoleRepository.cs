using Domain.Roles;

namespace Application.Abstractions;

public interface IRoleRepository
{
    Task<Role?> GetByNameAsync(RoleName name);
}
