using Api.Security;
using Application.Abstractions;
using Application.Common;
using Application.Users;
using Domain.Auditing;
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

        // US-001 — crear usuario (requiere permiso de creación sobre users).
        app.MapPost("/api/users", async (
            CreateUserCommand command,
            ICurrentUser currentUser,
            IPermissionService permissions,
            CreateUserService createUser,
            IAuditLog audit) =>
        {
            var denied = await EndpointAuthorization.CheckAsync(currentUser, permissions, Resource.Users, PermissionAction.Create);
            if (denied is not null)
            {
                return denied;
            }

            try
            {
                var dto = await createUser.CreateAsync(command);
                await audit.RecordAsync(currentUser.UserId, dto.Id, AuditActions.UserCreated);
                return Results.Created($"/api/users/{dto.Id}", dto);
            }
            catch (ValidationException ex)
            {
                return Results.Json(new { field = ex.Field, message = ex.Message }, statusCode: StatusCodes.Status400BadRequest);
            }
        });

        // US-003 — editar datos de un usuario (requiere permiso de actualización sobre users).
        app.MapPut("/api/users/{id:guid}", async (
            Guid id,
            EditUserCommand command,
            ICurrentUser currentUser,
            IPermissionService permissions,
            EditUserService editUser,
            IAuditLog audit) =>
        {
            var denied = await EndpointAuthorization.CheckAsync(currentUser, permissions, Resource.Users, PermissionAction.Update);
            if (denied is not null)
            {
                return denied;
            }

            try
            {
                var dto = await editUser.EditAsync(id, command);
                await audit.RecordAsync(currentUser.UserId, id, AuditActions.UserUpdated);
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

        // US-003 (estado) / US-008 — cambiar el estado activo/inactivo (requiere users:Update).
        app.MapPatch("/api/users/{id:guid}/status", async (
            Guid id,
            StatusChangeRequest request,
            ICurrentUser currentUser,
            IPermissionService permissions,
            ChangeUserStatusService changeStatus,
            IAuditLog audit) =>
        {
            var denied = await EndpointAuthorization.CheckAsync(currentUser, permissions, Resource.Users, PermissionAction.Update);
            if (denied is not null)
            {
                return denied;
            }

            if (!Enum.TryParse<UserStatus>(request.Status, ignoreCase: true, out var status))
            {
                return Results.Json(new { field = "status", message = "Estado inválido." }, statusCode: StatusCodes.Status400BadRequest);
            }

            try
            {
                await changeStatus.ChangeAsync(currentUser.UserId, id, status);
                await audit.RecordAsync(currentUser.UserId, id, AuditActions.UserStatusChanged, status.ToString());
                return Results.NoContent();
            }
            catch (ValidationException ex)
            {
                return Results.Json(new { field = ex.Field, message = ex.Message }, statusCode: StatusCodes.Status400BadRequest);
            }
            catch (BusinessRuleException ex)
            {
                return Results.Json(new { message = ex.Message }, statusCode: StatusCodes.Status409Conflict);
            }
            catch (NotFoundException)
            {
                return Results.NotFound();
            }
        });

        // US-018 — reseteo de contraseña por Admin (requiere users:Update).
        app.MapPost("/api/users/{id:guid}/reset-password", async (
            Guid id,
            ResetPasswordRequest request,
            ICurrentUser currentUser,
            IPermissionService permissions,
            ResetPasswordService resetPassword,
            IAuditLog audit) =>
        {
            var denied = await EndpointAuthorization.CheckAsync(currentUser, permissions, Resource.Users, PermissionAction.Update);
            if (denied is not null)
            {
                return denied;
            }

            try
            {
                await resetPassword.ResetAsync(currentUser.UserId, id, request.TemporaryPassword);
                await audit.RecordAsync(currentUser.UserId, id, AuditActions.PasswordReset);
                return Results.NoContent();
            }
            catch (ValidationException ex)
            {
                return Results.Json(new { field = ex.Field, message = ex.Message }, statusCode: StatusCodes.Status400BadRequest);
            }
            catch (BusinessRuleException ex)
            {
                return Results.Json(new { message = ex.Message }, statusCode: StatusCodes.Status409Conflict);
            }
            catch (NotFoundException)
            {
                return Results.NotFound();
            }
        });

        // US-004 — borrado lógico (requiere users:Delete).
        app.MapDelete("/api/users/{id:guid}", async (
            Guid id,
            ICurrentUser currentUser,
            IPermissionService permissions,
            DeleteUserService deleteUser,
            IAuditLog audit) =>
        {
            var denied = await EndpointAuthorization.CheckAsync(currentUser, permissions, Resource.Users, PermissionAction.Delete);
            if (denied is not null)
            {
                return denied;
            }

            try
            {
                await deleteUser.DeleteAsync(currentUser.UserId, id);
                await audit.RecordAsync(currentUser.UserId, id, AuditActions.UserDeleted);
                return Results.NoContent();
            }
            catch (BusinessRuleException ex)
            {
                return Results.Json(new { message = ex.Message }, statusCode: StatusCodes.Status409Conflict);
            }
            catch (NotFoundException)
            {
                return Results.NotFound();
            }
        });
    }

    public record StatusChangeRequest(string Status);

    public record ResetPasswordRequest(string TemporaryPassword);
}
