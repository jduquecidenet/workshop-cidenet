using Domain.Sessions;

namespace Application.Abstractions;

public interface ISessionRepository
{
    Task<Session?> FindByTokenAsync(Guid token);

    Task AddAsync(Session session);

    /// <summary>Elimina todas las sesiones de un usuario (regla de sesión única).</summary>
    Task RemoveByUserAsync(Guid userId);

    Task RemoveAsync(Guid token);

    Task SaveChangesAsync();
}
