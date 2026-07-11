using Application.Abstractions;
using Application.Common;
using Domain.Roles;
using Domain.Users;

namespace Application.Users;

/// <summary>
/// Cambia el estado (activo/inactivo) de un usuario. Protege al último Admin activo (US-003)
/// y, al inactivar, corta la sesión abierta del usuario de inmediato (US-008-USR).
/// </summary>
public class ChangeUserStatusService
{
    private readonly IUserRepository _users;
    private readonly ISessionRepository _sessions;

    public ChangeUserStatusService(IUserRepository users, ISessionRepository sessions)
    {
        _users = users;
        _sessions = sessions;
    }

    public async Task ChangeAsync(Guid actingUserId, Guid targetUserId, UserStatus newStatus)
    {
        if (newStatus != UserStatus.Active && newStatus != UserStatus.Inactive)
        {
            throw new ValidationException("status", "El estado solo puede ser Active o Inactive.");
        }

        var user = await _users.FindByIdAsync(targetUserId)
            ?? throw new NotFoundException("El usuario no existe.");

        if (newStatus == UserStatus.Inactive)
        {
            await GuardLastActiveAdminAsync(user, "No se puede inactivar al último Admin activo del sistema.");
            user.Deactivate();
            await _sessions.RemoveByUserAsync(user.Id); // corte de acceso inmediato
        }
        else
        {
            user.Activate();
        }

        await _sessions.SaveChangesAsync();
        await _users.SaveChangesAsync();
    }

    private async Task GuardLastActiveAdminAsync(User user, string message)
    {
        if (user.Role.Name == RoleName.Admin
            && user.Status == UserStatus.Active
            && await _users.CountActiveAdminsAsync() <= 1)
        {
            throw new BusinessRuleException(message);
        }
    }
}
