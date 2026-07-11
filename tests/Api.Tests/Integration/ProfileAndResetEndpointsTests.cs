using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Domain.Roles;

namespace Api.Tests.Integration;

/// <summary>
/// Tests de integración de la Iteración 8: actualización del propio perfil (US-007) y
/// reseteo de contraseña por Admin (US-018).
/// </summary>
public class ProfileAndResetEndpointsTests
{
    private const string Pwd = "S3gur@Clave2026";
    private const string AdminEmail = "admin.op@cidenet.com.co";

    private static object Login(string email, string password) => new { email, password };

    private static async Task<HttpClient> LoggedInAsync(TestWebAppFactory factory, string email, string password)
    {
        var client = factory.NewClient();
        var res = await client.PostAsJsonAsync("/api/auth/login", Login(email, password));
        Assert.Equal(HttpStatusCode.OK, res.StatusCode);
        return client;
    }

    // US-007 — un usuario actualiza su propio perfil
    [Fact]
    public async Task User_Can_Update_Own_Profile()
    {
        using var factory = new TestWebAppFactory();
        factory.SeedUser("ana.gomez@cidenet.com.co", Pwd, RoleName.Editor);
        var client = await LoggedInAsync(factory, "ana.gomez@cidenet.com.co", Pwd);

        var response = await client.PutAsJsonAsync("/api/me", new
        {
            firstName = "Ana María",
            secondName = (string?)null,
            lastName = "Gomez",
            email = "ana.gomez@cidenet.com.co",
        });

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var stream = await response.Content.ReadAsStreamAsync();
        using var doc = await JsonDocument.ParseAsync(stream);
        Assert.Equal("Ana María", doc.RootElement.GetProperty("firstName").GetString());
        Assert.Equal("Editor", doc.RootElement.GetProperty("role").GetString()); // el rol no cambia
    }

    // US-007 — actualizar el propio perfil con un email ya usado → 400
    [Fact]
    public async Task Update_Own_Profile_Rejects_Duplicate_Email()
    {
        using var factory = new TestWebAppFactory();
        factory.SeedUser("ana.gomez@cidenet.com.co", Pwd, RoleName.Editor);
        factory.SeedUser("otro@cidenet.com.co", Pwd, RoleName.Viewer);
        var client = await LoggedInAsync(factory, "ana.gomez@cidenet.com.co", Pwd);

        var response = await client.PutAsJsonAsync("/api/me", new
        {
            firstName = "Ana",
            secondName = (string?)null,
            lastName = "Gomez",
            email = "otro@cidenet.com.co",
        });

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    // US-007 — sin sesión no se puede actualizar el perfil
    [Fact]
    public async Task Update_Own_Profile_Without_Session_Returns_401()
    {
        using var factory = new TestWebAppFactory();
        factory.EnsureSeeded();
        var client = factory.NewClient();

        var response = await client.PutAsJsonAsync("/api/me", new
        {
            firstName = "X",
            secondName = (string?)null,
            lastName = "Y",
            email = "x@cidenet.com.co",
        });

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    // US-018 — Admin resetea la contraseña de un usuario; queda pendiente de cambio
    [Fact]
    public async Task Admin_Can_Reset_User_Password_And_Forces_Change_On_Next_Login()
    {
        using var factory = new TestWebAppFactory();
        factory.SeedUser(AdminEmail, Pwd, RoleName.Admin);
        var targetId = factory.SeedUser("ana.gomez@cidenet.com.co", Pwd, RoleName.Editor);
        var admin = await LoggedInAsync(factory, AdminEmail, Pwd);

        var reset = await admin.PostAsJsonAsync($"/api/users/{targetId}/reset-password", new { temporaryPassword = "Temp0r@l2026" });
        Assert.Equal(HttpStatusCode.NoContent, reset.StatusCode);

        // El usuario ahora inicia sesión con la temporal y queda obligado a cambiarla.
        var target = factory.NewClient();
        var login = await target.PostAsJsonAsync("/api/auth/login", Login("ana.gomez@cidenet.com.co", "Temp0r@l2026"));
        Assert.Equal(HttpStatusCode.OK, login.StatusCode);
        var stream = await login.Content.ReadAsStreamAsync();
        using var doc = await JsonDocument.ParseAsync(stream);
        Assert.True(doc.RootElement.GetProperty("mustChangePassword").GetBoolean());
    }

    // US-018 — un Admin no resetea su propia contraseña por esta vía
    [Fact]
    public async Task Admin_Cannot_Reset_Own_Password_Via_This_Endpoint()
    {
        using var factory = new TestWebAppFactory();
        var adminId = factory.SeedUser(AdminEmail, Pwd, RoleName.Admin);
        var admin = await LoggedInAsync(factory, AdminEmail, Pwd);

        var reset = await admin.PostAsJsonAsync($"/api/users/{adminId}/reset-password", new { temporaryPassword = "Temp0r@l2026" });

        Assert.Equal(HttpStatusCode.Conflict, reset.StatusCode);
    }

    // US-010-SEC / US-018 — Editor no puede resetear contraseñas (403)
    [Fact]
    public async Task Editor_Cannot_Reset_Password_403()
    {
        using var factory = new TestWebAppFactory();
        factory.SeedUser("editor@cidenet.com.co", Pwd, RoleName.Editor);
        var targetId = factory.SeedUser("ana.gomez@cidenet.com.co", Pwd, RoleName.Viewer);
        var editor = await LoggedInAsync(factory, "editor@cidenet.com.co", Pwd);

        var reset = await editor.PostAsJsonAsync($"/api/users/{targetId}/reset-password", new { temporaryPassword = "Temp0r@l2026" });

        Assert.Equal(HttpStatusCode.Forbidden, reset.StatusCode);
    }

    // US-018 — la contraseña temporal debe cumplir la política de fortaleza
    [Fact]
    public async Task Reset_With_Weak_Password_Returns_400()
    {
        using var factory = new TestWebAppFactory();
        factory.SeedUser(AdminEmail, Pwd, RoleName.Admin);
        var targetId = factory.SeedUser("ana.gomez@cidenet.com.co", Pwd, RoleName.Editor);
        var admin = await LoggedInAsync(factory, AdminEmail, Pwd);

        var reset = await admin.PostAsJsonAsync($"/api/users/{targetId}/reset-password", new { temporaryPassword = "weak" });

        Assert.Equal(HttpStatusCode.BadRequest, reset.StatusCode);
    }

    // US-018 — al resetear, la sesión del usuario objetivo se corta
    [Fact]
    public async Task Reset_Cuts_Target_Session()
    {
        using var factory = new TestWebAppFactory();
        factory.SeedUser(AdminEmail, Pwd, RoleName.Admin);
        var targetId = factory.SeedUser("ana.gomez@cidenet.com.co", Pwd, RoleName.Editor);
        var admin = await LoggedInAsync(factory, AdminEmail, Pwd);
        var target = await LoggedInAsync(factory, "ana.gomez@cidenet.com.co", Pwd);

        Assert.Equal(HttpStatusCode.OK, (await target.GetAsync("/api/me")).StatusCode);

        var reset = await admin.PostAsJsonAsync($"/api/users/{targetId}/reset-password", new { temporaryPassword = "Temp0r@l2026" });
        Assert.Equal(HttpStatusCode.NoContent, reset.StatusCode);

        Assert.Equal(HttpStatusCode.Unauthorized, (await target.GetAsync("/api/me")).StatusCode);
    }
}
