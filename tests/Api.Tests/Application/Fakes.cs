using Application.Abstractions;
using Domain.Roles;
using Domain.Users;

namespace Api.Tests.Application;

/// <summary>Repositorio de usuarios en memoria para los tests de la capa de aplicación.</summary>
public class InMemoryUserRepository : IUserRepository
{
    public List<User> Users { get; } = new();

    public Task<User?> FindByEmailAsync(string normalizedEmail)
    {
        var user = Users.FirstOrDefault(u => u.Email == normalizedEmail);
        return Task.FromResult(user);
    }

    public Task AddAsync(User user)
    {
        Users.Add(user);
        return Task.CompletedTask;
    }

    public Task SaveChangesAsync() => Task.CompletedTask;
}

/// <summary>Repositorio de roles en memoria: expone los 3 roles base.</summary>
public class InMemoryRoleRepository : IRoleRepository
{
    private readonly Dictionary<RoleName, Role> _roles = new()
    {
        [RoleName.Admin] = new Role(RoleName.Admin),
        [RoleName.Editor] = new Role(RoleName.Editor),
        [RoleName.Viewer] = new Role(RoleName.Viewer),
    };

    public Task<Role?> GetByNameAsync(RoleName name) =>
        Task.FromResult(_roles.TryGetValue(name, out var role) ? role : null);

    public Role Get(RoleName name) => _roles[name];
}

/// <summary>Hasher fake determinista: permite verificar que la contraseña se hashea (no se guarda en claro).</summary>
public class FakePasswordHasher : IPasswordHasher
{
    public const string Prefix = "fakehash::";

    public string Hash(string password) => Prefix + password;

    public bool Verify(string password, string hash) => hash == Prefix + password;
}
