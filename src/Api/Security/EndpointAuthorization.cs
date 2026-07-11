using Application.Abstractions;
using Domain.Permissions;

namespace Api.Security;

/// <summary>
/// Comprobación de autorización server-side para endpoints: exige sesión válida (401) y que
/// el rol tenga permiso sobre el recurso/acción según la matriz (403). Es el enforcement real,
/// independiente de lo que la UI muestre (US-010-SEC).
/// </summary>
public static class EndpointAuthorization
{
    public static async Task<IResult?> CheckAsync(
        ICurrentUser currentUser, IPermissionService permissions, Resource resource, PermissionAction action)
    {
        if (!currentUser.IsAuthenticated)
        {
            return Results.Unauthorized();
        }

        if (!await permissions.IsAllowedAsync(currentUser.Role, resource, action))
        {
            return Results.Json(new { message = "No autorizado." }, statusCode: StatusCodes.Status403Forbidden);
        }

        return null;
    }
}
