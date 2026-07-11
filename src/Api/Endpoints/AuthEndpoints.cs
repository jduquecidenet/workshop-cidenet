using Api.Security;
using Application.Abstractions;
using Application.Auth;
using Application.Common;
using Application.Users;

namespace Api.Endpoints;

public static class AuthEndpoints
{
    public record LoginRequest(string Email, string Password);

    public record ChangePasswordRequest(string CurrentPassword, string NewPassword, string Confirmation);

    public static void MapAuthEndpoints(this WebApplication app)
    {
        app.MapPost("/api/auth/login", async (LoginRequest request, AuthService auth, HttpContext http) =>
        {
            var result = await auth.LoginAsync(request.Email, request.Password);
            if (!result.Succeeded)
            {
                var status = result.Locked ? StatusCodes.Status429TooManyRequests : StatusCodes.Status401Unauthorized;
                return Results.Json(new { message = result.Error }, statusCode: status);
            }

            http.Response.Cookies.Append(SessionCookie.Name, result.SessionToken!.Value.ToString(), SessionCookie.Options());
            return Results.Ok(new { mustChangePassword = result.MustChangePassword, role = result.Role!.Value.ToString() });
        });

        app.MapPost("/api/auth/logout", async (ICurrentUser currentUser, SessionService sessions, HttpContext http) =>
        {
            if (!currentUser.IsAuthenticated)
            {
                return Results.Unauthorized();
            }

            await sessions.LogoutAsync(currentUser.SessionToken);
            http.Response.Cookies.Delete(SessionCookie.Name, SessionCookie.Options());
            return Results.NoContent();
        });

        app.MapGet("/api/me", async (ICurrentUser currentUser, IUserRepository users) =>
        {
            if (!currentUser.IsAuthenticated)
            {
                return Results.Unauthorized();
            }

            var user = await users.FindByIdAsync(currentUser.UserId);
            return user is null ? Results.Unauthorized() : Results.Ok(UserDto.From(user));
        });

        app.MapPut("/api/me", async (EditUserCommand command, ICurrentUser currentUser, EditUserService editUser) =>
        {
            if (!currentUser.IsAuthenticated)
            {
                return Results.Unauthorized();
            }

            try
            {
                // Editar el propio perfil: no requiere permiso sobre 'users' (es su propia cuenta).
                var dto = await editUser.EditAsync(currentUser.UserId, command);
                return Results.Ok(dto);
            }
            catch (ValidationException ex)
            {
                return Results.Json(new { field = ex.Field, message = ex.Message }, statusCode: StatusCodes.Status400BadRequest);
            }
            catch (NotFoundException)
            {
                return Results.Unauthorized();
            }
        });

        app.MapPost("/api/me/change-password", async (ChangePasswordRequest request, ICurrentUser currentUser, ChangePasswordService changePassword) =>
        {
            if (!currentUser.IsAuthenticated)
            {
                return Results.Unauthorized();
            }

            try
            {
                await changePassword.ChangeAsync(currentUser.UserId, request.CurrentPassword, request.NewPassword, request.Confirmation);
                return Results.NoContent();
            }
            catch (ValidationException ex)
            {
                return Results.Json(new { field = ex.Field, message = ex.Message }, statusCode: StatusCodes.Status400BadRequest);
            }
        });
    }
}
