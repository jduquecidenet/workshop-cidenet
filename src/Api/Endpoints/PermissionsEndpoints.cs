using Api.Security;
using Application.Abstractions;
using Application.Auditing;
using Application.Common;
using Application.Permissions;
using Domain.Auditing;
using Domain.Permissions;
using Domain.Roles;

namespace Api.Endpoints;

public static class PermissionsEndpoints
{
    public record UpdatePermissionRequest(string Role, string Resource, string Action, bool Allowed);

    public static void MapPermissionsEndpoints(this WebApplication app)
    {
        // US-005 — ver la matriz de permisos (requiere permissions:Read → Admin/Editor).
        app.MapGet("/api/permissions", async (
            ICurrentUser currentUser,
            IPermissionService permissions,
            PermissionMatrixService matrix) =>
        {
            var denied = await EndpointAuthorization.CheckAsync(currentUser, permissions, Resource.Permissions, PermissionAction.Read);
            if (denied is not null)
            {
                return denied;
            }

            return Results.Ok(await matrix.GetMatrixAsync());
        });

        // US-006 — activar/desactivar un permiso (requiere permissions:Update → Admin).
        app.MapPut("/api/permissions", async (
            UpdatePermissionRequest request,
            ICurrentUser currentUser,
            IPermissionService permissions,
            PermissionMatrixService matrix,
            IAuditLog audit) =>
        {
            var denied = await EndpointAuthorization.CheckAsync(currentUser, permissions, Resource.Permissions, PermissionAction.Update);
            if (denied is not null)
            {
                return denied;
            }

            if (!Enum.TryParse<RoleName>(request.Role, true, out var role)
                || !Enum.TryParse<Resource>(request.Resource, true, out var resource)
                || !Enum.TryParse<PermissionAction>(request.Action, true, out var action))
            {
                return Results.Json(new { message = "Parámetros de permiso inválidos." }, statusCode: StatusCodes.Status400BadRequest);
            }

            try
            {
                await matrix.UpdateAsync(role, resource, action, request.Allowed);
                await audit.RecordAsync(currentUser.UserId, null, AuditActions.PermissionChanged,
                    $"{role}/{resource}/{action}={request.Allowed}");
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

        // US-012 — los roles son de solo lectura (no se crean ni se eliminan).
        app.MapGet("/api/roles", async (ICurrentUser currentUser, IPermissionService permissions) =>
        {
            var denied = await EndpointAuthorization.CheckAsync(currentUser, permissions, Resource.Roles, PermissionAction.Read);
            if (denied is not null)
            {
                return denied;
            }

            var roles = Enum.GetValues<RoleName>().Select(r => new { name = r.ToString() });
            return Results.Ok(roles);
        });

        // US-015 — reporte del log de auditoría (solo Admin).
        app.MapGet("/api/audit-log", async (
            DateTime? from,
            DateTime? to,
            Guid? targetUserId,
            ICurrentUser currentUser,
            AuditReportService report) =>
        {
            if (!currentUser.IsAuthenticated)
            {
                return Results.Unauthorized();
            }

            if (currentUser.Role != RoleName.Admin)
            {
                return Results.Json(new { message = "Solo un Admin puede consultar el log de auditoría." }, statusCode: StatusCodes.Status403Forbidden);
            }

            return Results.Ok(await report.GetAsync(from, to, targetUserId));
        });
    }
}
