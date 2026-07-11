using System.Net;
using System.Net.Http.Json;
using Domain.Roles;
using Domain.Users;
using Infrastructure.Persistence;

namespace Api.Tests.Integration;

/// <summary>
/// Tests de integración de la Iteración 5: autenticación por cookie de sesión, endpoint
/// protegido, expiración, logout y gate de cambio de contraseña obligatorio.
/// Escenarios de US-017-AUTH y US-010-SEC (sesión requerida / sesión expirada).
/// </summary>
public class AuthEndpointsTests
{
    private const string UserEmail = "ana.gomez@cidenet.com.co";
    private const string UserPassword = "S3gur@Clave2026";

    private static object Login(string email, string password) => new { email, password };

    // US-017-AUTH — login válido establece la cookie de sesión
    [Fact]
    public async Task Login_Valid_Returns_Ok_And_Sets_Session_Cookie()
    {
        using var factory = new TestWebAppFactory();
        factory.SeedUser(UserEmail, UserPassword, RoleName.Editor);
        var client = factory.NewClient();

        var response = await client.PostAsJsonAsync("/api/auth/login", Login(UserEmail, UserPassword));

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Contains(response.Headers.GetValues("Set-Cookie"), c => c.Contains("sid"));
    }

    // US-017-AUTH — credenciales inválidas → 401 con mensaje genérico
    [Fact]
    public async Task Login_Wrong_Password_Returns_401()
    {
        using var factory = new TestWebAppFactory();
        factory.SeedUser(UserEmail, UserPassword, RoleName.Editor);
        var client = factory.NewClient();

        var response = await client.PostAsJsonAsync("/api/auth/login", Login(UserEmail, "WrongPass123!"));

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    // US-008-USR — usuario inactivo no puede autenticarse
    [Fact]
    public async Task Login_Inactive_User_Returns_401()
    {
        using var factory = new TestWebAppFactory();
        factory.SeedUser(UserEmail, UserPassword, RoleName.Editor, UserStatus.Inactive);
        var client = factory.NewClient();

        var response = await client.PostAsJsonAsync("/api/auth/login", Login(UserEmail, UserPassword));

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    // US-010-SEC — petición sin sesión es rechazada
    [Fact]
    public async Task Protected_Endpoint_Without_Session_Returns_401()
    {
        using var factory = new TestWebAppFactory();
        factory.EnsureSeeded();
        var client = factory.NewClient();

        var response = await client.GetAsync("/api/me");

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    // US-017-AUTH — con sesión válida el endpoint protegido responde
    [Fact]
    public async Task Me_With_Valid_Session_Returns_Current_User()
    {
        using var factory = new TestWebAppFactory();
        factory.SeedUser(UserEmail, UserPassword, RoleName.Editor);
        var client = factory.NewClient();
        await client.PostAsJsonAsync("/api/auth/login", Login(UserEmail, UserPassword));

        var response = await client.GetAsync("/api/me");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var body = await response.Content.ReadAsStringAsync();
        Assert.Contains(UserEmail, body);
    }

    // US-010-SEC — la sesión expira por inactividad (15 min)
    [Fact]
    public async Task Session_Expired_Returns_401()
    {
        using var factory = new TestWebAppFactory();
        factory.SeedUser(UserEmail, UserPassword, RoleName.Editor);
        var client = factory.NewClient();
        await client.PostAsJsonAsync("/api/auth/login", Login(UserEmail, UserPassword));

        factory.Clock.Advance(TimeSpan.FromMinutes(16));
        var response = await client.GetAsync("/api/me");

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    // US-017-AUTH — logout invalida la sesión
    [Fact]
    public async Task Logout_Invalidates_Session()
    {
        using var factory = new TestWebAppFactory();
        factory.SeedUser(UserEmail, UserPassword, RoleName.Editor);
        var client = factory.NewClient();
        await client.PostAsJsonAsync("/api/auth/login", Login(UserEmail, UserPassword));

        var logout = await client.PostAsync("/api/auth/logout", null);
        Assert.Equal(HttpStatusCode.NoContent, logout.StatusCode);

        var afterLogout = await client.GetAsync("/api/me");
        Assert.Equal(HttpStatusCode.Unauthorized, afterLogout.StatusCode);
    }

    // US-017-AUTH — el usuario con contraseña temporal no puede usar el sistema hasta cambiarla
    [Fact]
    public async Task ForcedChange_User_Is_Blocked_Until_Password_Changed()
    {
        using var factory = new TestWebAppFactory();
        factory.EnsureSeeded(); // el admin sembrado tiene MustChangePassword = true
        var client = factory.NewClient();
        await client.PostAsJsonAsync("/api/auth/login", Login(DatabaseSeeder.DefaultAdminEmail, DatabaseSeeder.DefaultAdminPassword));

        var blocked = await client.GetAsync("/api/me");
        Assert.Equal(HttpStatusCode.Forbidden, blocked.StatusCode);

        var change = await client.PostAsJsonAsync("/api/me/change-password", new
        {
            currentPassword = DatabaseSeeder.DefaultAdminPassword,
            newPassword = "Nuev@Clave2026",
            confirmation = "Nuev@Clave2026",
        });
        Assert.Equal(HttpStatusCode.NoContent, change.StatusCode);

        var afterChange = await client.GetAsync("/api/me");
        Assert.Equal(HttpStatusCode.OK, afterChange.StatusCode);
    }

    // US-017-AUTH — cambio de contraseña con contraseña actual incorrecta → 400 (campo currentPassword)
    [Fact]
    public async Task ChangePassword_Wrong_Current_Returns_400()
    {
        using var factory = new TestWebAppFactory();
        factory.EnsureSeeded();
        var client = factory.NewClient();
        await client.PostAsJsonAsync("/api/auth/login", Login(DatabaseSeeder.DefaultAdminEmail, DatabaseSeeder.DefaultAdminPassword));

        var change = await client.PostAsJsonAsync("/api/me/change-password", new
        {
            currentPassword = "Incorrecta1!",
            newPassword = "Nuev@Clave2026",
            confirmation = "Nuev@Clave2026",
        });

        Assert.Equal(HttpStatusCode.BadRequest, change.StatusCode);
        var body = await change.Content.ReadAsStringAsync();
        Assert.Contains("currentPassword", body);
    }
}
