using Application.Abstractions;
using Application.Auth;
using Domain.Users;

namespace Api.Security;

/// <summary>
/// Autentica la petición a partir de la cookie de sesión: valida el token (expiración por
/// inactividad y renovación deslizante), carga el usuario y, si sigue activo, puebla
/// <see cref="CurrentUser"/>. Si algo falla, la petición queda como no autenticada.
/// </summary>
public class SessionAuthenticationMiddleware
{
    private readonly RequestDelegate _next;

    public SessionAuthenticationMiddleware(RequestDelegate next)
    {
        _next = next;
    }

    public async Task InvokeAsync(HttpContext context, SessionService sessions, IUserRepository users, CurrentUser currentUser)
    {
        if (context.Request.Cookies.TryGetValue(SessionCookie.Name, out var raw)
            && Guid.TryParse(raw, out var token))
        {
            var session = await sessions.ValidateAsync(token);
            if (session is not null)
            {
                var user = await users.FindByIdAsync(session.UserId);
                if (user is not null && user.Status == UserStatus.Active)
                {
                    currentUser.SignIn(user.Id, user.Role.Name, user.MustChangePassword, token);
                }
            }
        }

        await _next(context);
    }
}
