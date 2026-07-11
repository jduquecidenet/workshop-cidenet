using Application.Abstractions;
using Domain.Auth;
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

    public Task<(IReadOnlyList<User> Items, int Total)> SearchAsync(
        string? search, RoleName? role, UserStatus? status, int page, int pageSize)
    {
        IEnumerable<User> query = Users.Where(u => u.Status != UserStatus.Deleted);

        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim().ToLower();
            query = query.Where(u =>
                u.Email.ToLower().Contains(term)
                || u.FirstName.ToLower().Contains(term)
                || (u.SecondName != null && u.SecondName.ToLower().Contains(term))
                || u.LastName.ToLower().Contains(term));
        }

        if (role.HasValue)
        {
            query = query.Where(u => u.Role.Name == role.Value);
        }

        if (status.HasValue)
        {
            query = query.Where(u => u.Status == status.Value);
        }

        var ordered = query.OrderBy(u => u.Email).ToList();
        var items = ordered.Skip((page - 1) * pageSize).Take(pageSize).ToList();
        return Task.FromResult(((IReadOnlyList<User>)items, ordered.Count));
    }

    public Task<int> CountActiveAdminsAsync() =>
        Task.FromResult(Users.Count(u => u.Status == UserStatus.Active && u.Role.Name == RoleName.Admin));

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

/// <summary>Store de throttle de login en memoria.</summary>
public class InMemoryLoginThrottleRepository : ILoginThrottleRepository
{
    public List<LoginThrottle> Throttles { get; } = new();

    public Task<LoginThrottle?> FindByKeyAsync(string key) =>
        Task.FromResult(Throttles.FirstOrDefault(t => t.Key == key));

    public Task AddAsync(LoginThrottle throttle)
    {
        Throttles.Add(throttle);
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
