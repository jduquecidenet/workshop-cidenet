using Application.Abstractions;
using Domain.Roles;
using Domain.Sessions;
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

    public Task<User?> FindByIdAsync(Guid id)
    {
        var user = Users.FirstOrDefault(u => u.Id == id);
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

/// <summary>Store de sesiones en memoria. Refleja la regla de sesión única a nivel de repositorio.</summary>
public class InMemorySessionRepository : ISessionRepository
{
    public List<Session> Sessions { get; } = new();

    public Task<Session?> FindByTokenAsync(Guid token) =>
        Task.FromResult(Sessions.FirstOrDefault(s => s.Token == token));

    public Task AddAsync(Session session)
    {
        Sessions.Add(session);
        return Task.CompletedTask;
    }

    public Task RemoveByUserAsync(Guid userId)
    {
        Sessions.RemoveAll(s => s.UserId == userId);
        return Task.CompletedTask;
    }

    public Task RemoveAsync(Guid token)
    {
        Sessions.RemoveAll(s => s.Token == token);
        return Task.CompletedTask;
    }

    public Task SaveChangesAsync() => Task.CompletedTask;
}

/// <summary>Reloj controlable para testear la expiración por inactividad de forma determinista.</summary>
public class FakeClock : IClock
{
    public FakeClock(DateTime now)
    {
        UtcNow = now;
    }

    public DateTime UtcNow { get; set; }

    public void Advance(TimeSpan by) => UtcNow = UtcNow.Add(by);
}
