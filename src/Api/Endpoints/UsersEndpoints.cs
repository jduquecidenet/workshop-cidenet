using Api.Security;
using Application.Abstractions;
using Application.Common;
using Application.Users;
using Domain.Permissions;
using Domain.Roles;
using Domain.Users;

namespace Api.Endpoints;

public static class UsersEndpoints
{
    public static void MapUsersEndpoints(this WebApplication app)
    {
        // US-002 — listar/buscar/filtrar usuarios (requiere permiso de lectura sobre users).
        app.MapGet("/api/users", async (
            string? search,
            string? role,
            string? status,
            int? page,
            ICurrentUser currentUser,
            IPermissionService permissions,
            ListUsersService listUsers) =>
        {
            var denied = await EndpointAuthorization.CheckAsync(currentUser, permissions, Resource.Users, PermissionAction.Read);
            if (denied is not null)
            {
                return denied;
            }

            var query = new ListUsersQuery
            {
                Search = search,
                Role = Enum.TryParse<RoleName>(role, ignoreCase: true, out var r) ? r : null,
                Status = Enum.TryParse<UserStatus>(status, ignoreCase: true, out var s) ? s : null,
                Page = page ?? 1,
            };

            return Results.Ok(await listUsers.ListAsync(query));
        });

        // US-003 — editar datos de un usuario (requiere permiso de actualización sobre users).
        app.MapPut("/api/users/{id:guid}", async (
            Guid id,
            EditUserCommand command,
            ICurrentUser currentUser,
            IPermissionService permissions,
            EditUserService editUser) =>
        {
            var denied = await EndpointAuthorization.CheckAsync(currentUser, permissions, Resource.Users, PermissionAction.Update);
            if (denied is not null)
            {
                return denied;
            }

            try
            {
                var dto = await editUser.EditAsync(id, command);
                return Results.Ok(dto);
            }
            catch (ValidationException ex)
            {
                return Results.Json(new { field = ex.Field, message = ex.Message }, statusCode: StatusCodes.Status400BadRequest);
            }
            catch (NotFoundException)
            {
                return Results.NotFound();
            }
        });
    }
}
