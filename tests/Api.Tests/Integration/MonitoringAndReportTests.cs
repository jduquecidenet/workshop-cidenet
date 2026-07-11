using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Domain.Roles;

namespace Api.Tests.Integration;

/// <summary>
/// Tests de integración de la Iteración 10: bloqueo temporal por intentos fallidos (US-013) y
/// reporte del log de auditoría, solo Admin (US-015).
/// </summary>
public class MonitoringAndReportTests
{
    private const string Pwd = "S3gur@Clave2026";
    private const string AdminEmail = "admin.op@cidenet.com.co";
    private const string UserEmail = "ana.gomez@cidenet.com.co";

    private static object Login(string email, string password) => new { email, password };

    private static async Task<HttpClient> LoggedInAsync(TestWebAppFactory factory, string email, string password)
    {
        var client = factory.NewClient();
        var res = await client.PostAsJsonAsync("/api/auth/login", Login(email, password));
        Assert.Equal(HttpStatusCode.OK, res.StatusCode);
        return client;
    }

    // US-013 — tras 5 intentos fallidos en 5 min, la cuenta se bloquea 15 min (aún con clave correcta)
    [Fact]
    public async Task Account_Locks_After_Five_Failed_Attempts_And_Unlocks_After_15_Minutes()
    {
        using var factory = new TestWebAppFactory();
        factory.SeedUser(UserEmail, Pwd, RoleName.Editor);
        var client = factory.NewClient();

        for (var i = 0; i < 5; i++)
        {
            var bad = await client.PostAsJsonAsync("/api/auth/login", Login(UserEmail, "WrongPass123"));
            Assert.Equal(HttpStatusCode.Unauthorized, bad.StatusCode);
        }

        // Bloqueado: aun con la contraseña correcta, se rechaza (429).
        var lockedOut = await client.PostAsJsonAsync("/api/auth/login", Login(UserEmail, Pwd));
        Assert.Equal(HttpStatusCode.TooManyRequests, lockedOut.StatusCode);

        // Pasados 15 minutos, el bloqueo expira y el login correcto funciona.
        factory.Clock.Advance(TimeSpan.FromMinutes(16));
        var afterUnlock = await client.PostAsJsonAsync("/api/auth/login", Login(UserEmail, Pwd));
        Assert.Equal(HttpStatusCode.OK, afterUnlock.StatusCode);
    }

    // US-015 — Admin consulta el reporte del log de auditoría
    [Fact]
    public async Task Admin_Can_Read_Audit_Log_Report()
    {
        using var factory = new TestWebAppFactory();
        factory.SeedUser(AdminEmail, Pwd, RoleName.Admin);
        var admin = await LoggedInAsync(factory, AdminEmail, Pwd);

        // Genera una entrada de auditoría creando un usuario.
        await admin.PostAsJsonAsync("/api/users", new
        {
            firstName = "Ana",
            secondName = (string?)null,
            lastName = "Gomez",
            email = UserEmail,
            password = Pwd,
            passwordConfirmation = Pwd,
            role = "Editor",
        });

        var response = await admin.GetAsync("/api/audit-log");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var stream = await response.Content.ReadAsStreamAsync();
        using var doc = await JsonDocument.ParseAsync(stream);
        Assert.True(doc.RootElement.GetArrayLength() >= 1);
    }

    // US-015 — Editor no puede ver el reporte de auditoría (403)
    [Fact]
    public async Task Editor_Cannot_Read_Audit_Log_403()
    {
        using var factory = new TestWebAppFactory();
        factory.SeedUser("editor@cidenet.com.co", Pwd, RoleName.Editor);
        var editor = await LoggedInAsync(factory, "editor@cidenet.com.co", Pwd);

        var response = await editor.GetAsync("/api/audit-log");

        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
    }

    // US-015 — Viewer no puede ver el reporte de auditoría (403)
    [Fact]
    public async Task Viewer_Cannot_Read_Audit_Log_403()
    {
        using var factory = new TestWebAppFactory();
        factory.SeedUser("viewer@cidenet.com.co", Pwd, RoleName.Viewer);
        var viewer = await LoggedInAsync(factory, "viewer@cidenet.com.co", Pwd);

        var response = await viewer.GetAsync("/api/audit-log");

        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
    }

    // US-015 — sin sesión, el reporte se rechaza (401)
    [Fact]
    public async Task Audit_Log_Without_Session_Returns_401()
    {
        using var factory = new TestWebAppFactory();
        factory.EnsureSeeded();
        var client = factory.NewClient();

        var response = await client.GetAsync("/api/audit-log");

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }
}
