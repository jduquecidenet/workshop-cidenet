namespace Api.Security;

/// <summary>
/// Gate de cambio de contraseña obligatorio (US-017-AUTH): un usuario autenticado con
/// contraseña temporal solo puede cambiarla o cerrar sesión; cualquier otra ruta se rechaza,
/// de modo que no pueda "saltarse" el cambio navegando a otra URL.
/// </summary>
public class ForcedPasswordChangeMiddleware
{
    private static readonly string[] AllowedPaths =
    {
        "/api/me/change-password",
        "/api/auth/logout",
    };

    private readonly RequestDelegate _next;

    public ForcedPasswordChangeMiddleware(RequestDelegate next)
    {
        _next = next;
    }

    public async Task InvokeAsync(HttpContext context, CurrentUser currentUser)
    {
        if (currentUser.IsAuthenticated && currentUser.MustChangePassword)
        {
            var path = context.Request.Path.Value?.ToLowerInvariant() ?? string.Empty;
            if (!AllowedPaths.Contains(path))
            {
                context.Response.StatusCode = StatusCodes.Status403Forbidden;
                await context.Response.WriteAsJsonAsync(new { code = "password_change_required" });
                return;
            }
        }

        await _next(context);
    }
}
