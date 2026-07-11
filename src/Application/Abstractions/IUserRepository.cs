using Domain.Users;

namespace Application.Abstractions;

public interface IUserRepository
{
    /// <summary>Busca un usuario por su email ya normalizado, en cualquier estado (incluido borrado).</summary>
    Task<User?> FindByEmailAsync(string normalizedEmail);

    Task<User?> FindByIdAsync(Guid id);

    Task AddAsync(User user);

    Task SaveChangesAsync();
}
