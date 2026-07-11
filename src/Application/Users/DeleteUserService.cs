using Application.Abstractions;
using Application.Common;
using Domain.Roles;
using Domain.Users;

namespace Application.Users;

/// <summary>
/// Borrado lógico de un usuario (US-004): pasa a estado "borrado". No se puede eliminar la
/// propia cuenta ni al último Admin activo. Es idempotente (borrar dos veces no falla) y corta
/// la sesión del usuario borrado.
/// </summary>
public class DeleteUserService
{
    private readonly IUserRepository _users;
    private readonly ISessionRepository _sessions;

    public DeleteUserService(IUserRepository users, ISessionRepository sessions)
    {
        _users = users;
        _sessions = sessions;
    }

    public async Task DeleteAsync(Guid actingUserId, Guid targetUserId)
    {
        var user = await _users.FindByIdAsync(targetUserId)
            ?? throw new NotFoundException("El usuario no existe.");

        if (user.Status == UserStatus.Deleted)
        {
            return; // idempotente: ya está borrado
        }

        if (targetUserId == actingUserId)
        {
            throw new BusinessRuleException("No puedes eliminar tu propia cuenta.");
        }

        if (user.Role.Name == RoleName.Admin
            && user.Status == UserStatus.Active
            && await _users.CountActiveAdminsAsync() <= 1)
        {
            throw new BusinessRuleException("No se puede eliminar al último Admin activo del sistema.");
        }

        user.Delete();
        await _sessions.RemoveByUserAsync(user.Id);
        await _sessions.SaveChangesAsync();
        await _users.SaveChangesAsync();
    }
}
