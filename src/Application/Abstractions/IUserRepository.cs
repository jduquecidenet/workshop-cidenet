using Domain.Roles;
using Domain.Users;

namespace Application.Abstractions;

public interface IUserRepository
{
    /// <summary>Busca un usuario por su email ya normalizado, en cualquier estado (incluido borrado).</summary>
    Task<User?> FindByEmailAsync(string normalizedEmail);

    Task<User?> FindByIdAsync(Guid id);

    /// <summary>
    /// Busca usuarios (excluyendo borrados) con búsqueda parcial insensible a mayúsculas sobre
    /// nombre/email y filtros opcionales de rol y estado, paginado. Devuelve la página y el total.
    /// </summary>
    Task<(IReadOnlyList<User> Items, int Total)> SearchAsync(
        string? search, RoleName? role, UserStatus? status, int page, int pageSize);

    /// <summary>Cuenta los usuarios con rol Admin en estado activo (para proteger al último Admin).</summary>
    Task<int> CountActiveAdminsAsync();

    Task AddAsync(User user);

    Task SaveChangesAsync();
}
