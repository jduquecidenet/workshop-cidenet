using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Domain.Roles;
using Domain.Users;
using Infrastructure.Persistence;
using Microsoft.Extensions.DependencyInjection;

namespace Api.Tests.Integration;

/// <summary>
/// Tests de integración de la Iteración 7: cambio de estado y borrado lógico de usuarios.
/// Escenarios de US-004 (borrado lógico, último Admin, no auto-eliminación, idempotencia),
/// la parte de estado de US-003 (no inactivar al último Admin) y US-008-USR (corte de sesión).
/// </summary>
public class UsersLifecycleEndpointsTests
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

    private static async Task<int> ListTotalAsync(HttpClient client)
    {
        var response = await client.GetAsync("/api/users");
        var stream = await response.Content.ReadAsStreamAsync();
        using var doc = await JsonDocument.ParseAsync(stream);
        return doc.RootElement.GetProperty("total").GetInt32();
    }

    // US-004 — Admin elimina (borrado lógico) un usuario; deja de aparecer en el listado
    [Fact]
    public async Task Admin_Can_Soft_Delete_User_And_It_Disappears_From_List()
    {
        using var factory = new TestWebAppFactory();
        factory.SeedUser(AdminEmail, Pwd, RoleName.Admin);
        var targetId = factory.SeedUser("target@cidenet.com.co", Pwd, RoleName.Editor);
        var client = await LoggedInAsync(factory, AdminEmail, Pwd);

        var before = await ListTotalAsync(client);
        var delete = await client.DeleteAsync($"/api/users/{targetId}");
        var after = await ListTotalAsync(client);

        Assert.Equal(HttpStatusCode.NoContent, delete.StatusCode);
        Assert.Equal(before - 1, after);
    }

    // US-004 — no se puede eliminar la propia cuenta
    [Fact]
    public async Task Cannot_Delete_Own_Account()
    {
        using var factory = new TestWebAppFactory();
        var adminId = factory.SeedUser(AdminEmail, Pwd, RoleName.Admin);
        var client = await LoggedInAsync(factory, AdminEmail, Pwd);

        var response = await client.DeleteAsync($"/api/users/{adminId}");

        Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);
    }

    // US-004 — el borrado es idempotente ante doble submit
    [Fact]
    public async Task Delete_Is_Idempotent()
    {
        using var factory = new TestWebAppFactory();
        factory.SeedUser(AdminEmail, Pwd, RoleName.Admin);
        var targetId = factory.SeedUser("target@cidenet.com.co", Pwd, RoleName.Editor);
        var client = await LoggedInAsync(factory, AdminEmail, Pwd);

        var first = await client.DeleteAsync($"/api/users/{targetId}");
        var second = await client.DeleteAsync($"/api/users/{targetId}");

        Assert.Equal(HttpStatusCode.NoContent, first.StatusCode);
        Assert.Equal(HttpStatusCode.NoContent, second.StatusCode);
    }

    // US-010-SEC / US-004 — Editor no puede eliminar (403)
    [Fact]
    public async Task Editor_Cannot_Delete_403()
    {
        using var factory = new TestWebAppFactory();
        factory.SeedUser("editor@cidenet.com.co", Pwd, RoleName.Editor);
        var targetId = factory.SeedUser("target@cidenet.com.co", Pwd, RoleName.Viewer);
        var client = await LoggedInAsync(factory, "editor@cidenet.com.co", Pwd);

        var response = await client.DeleteAsync($"/api/users/{targetId}");

        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
    }

    // US-004 — eliminar un usuario inexistente devuelve 404
    [Fact]
    public async Task Delete_NonExistent_Returns_404()
    {
        using var factory = new TestWebAppFactory();
        factory.SeedUser(AdminEmail, Pwd, RoleName.Admin);
        var client = await LoggedInAsync(factory, AdminEmail, Pwd);

        var response = await client.DeleteAsync($"/api/users/{Guid.NewGuid()}");

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    // US-003 (estado) — no se puede inactivar al último Admin activo
    [Fact]
    public async Task Cannot_Deactivate_Last_Active_Admin()
    {
        using var factory = new TestWebAppFactory();
        var adminId = factory.SeedUser(AdminEmail, Pwd, RoleName.Admin);
        var client = await LoggedInAsync(factory, AdminEmail, Pwd);

        // Deja al admin operador como único Admin activo eliminando al admin sembrado por defecto.
        // (El admin por defecto se inactiva vía su propio id; aquí basta con dejar uno solo.)
        // Inactivar a otro Admin para reducir a uno activo:
        // Primero, inactivar al admin por defecto no es posible sin su id; usamos el conteo real:
        // el operador es Admin; si es el último activo, inactivarse a sí mismo debe bloquearse.

        // Para forzar "último Admin", inactivamos primero cualquier otro admin activo.
        // El seeder crea admin@cidenet.com.co (Admin activo). Lo inactivamos por su id.
        Guid defaultAdminId;
        using (var scope = factory.Services.CreateScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
            defaultAdminId = db.Users.First(u => u.Email == DatabaseSeeder.DefaultAdminEmail).Id;
        }

        var deactivateOther = await client.PatchAsJsonAsync($"/api/users/{defaultAdminId}/status", new { status = "Inactive" });
        Assert.Equal(HttpStatusCode.NoContent, deactivateOther.StatusCode);

        // Ahora el operador es el único Admin activo: inactivarse debe bloquearse.
        var deactivateSelf = await client.PatchAsJsonAsync($"/api/users/{adminId}/status", new { status = "Inactive" });
        Assert.Equal(HttpStatusCode.Conflict, deactivateSelf.StatusCode);
    }

    // US-001 — Admin crea un usuario (endpoint HTTP)
    [Fact]
    public async Task Admin_Can_Create_User()
    {
        using var factory = new TestWebAppFactory();
        factory.SeedUser(AdminEmail, Pwd, RoleName.Admin);
        var client = await LoggedInAsync(factory, AdminEmail, Pwd);

        var response = await client.PostAsJsonAsync("/api/users", new
        {
            firstName = "Nueva",
            secondName = (string?)null,
            lastName = "Persona",
            email = "nueva.persona@cidenet.com.co",
            password = Pwd,
            passwordConfirmation = Pwd,
            role = "Editor",
        });

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        var stream = await response.Content.ReadAsStreamAsync();
        using var doc = await JsonDocument.ParseAsync(stream);
        Assert.Equal("nueva.persona@cidenet.com.co", doc.RootElement.GetProperty("email").GetString());
    }

    // US-010-SEC / US-001 — Editor no puede crear usuarios (403)
    [Fact]
    public async Task Editor_Cannot_Create_User_403()
    {
        using var factory = new TestWebAppFactory();
        factory.SeedUser("editor@cidenet.com.co", Pwd, RoleName.Editor);
        var client = await LoggedInAsync(factory, "editor@cidenet.com.co", Pwd);

        var response = await client.PostAsJsonAsync("/api/users", new
        {
            firstName = "X",
            secondName = (string?)null,
            lastName = "Y",
            email = "x.y@cidenet.com.co",
            password = Pwd,
            passwordConfirmation = Pwd,
            role = "Viewer",
        });

        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
    }

    // US-001 — crear con email duplicado → 400
    [Fact]
    public async Task Create_Duplicate_Email_Returns_400()
    {
        using var factory = new TestWebAppFactory();
        factory.SeedUser(AdminEmail, Pwd, RoleName.Admin);
        factory.SeedUser("existente@cidenet.com.co", Pwd, RoleName.Editor);
        var client = await LoggedInAsync(factory, AdminEmail, Pwd);

        var response = await client.PostAsJsonAsync("/api/users", new
        {
            firstName = "Otra",
            secondName = (string?)null,
            lastName = "Persona",
            email = "existente@cidenet.com.co",
            password = Pwd,
            passwordConfirmation = Pwd,
            role = "Editor",
        });

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        var stream = await response.Content.ReadAsStreamAsync();
        using var doc = await JsonDocument.ParseAsync(stream);
        Assert.Equal("email", doc.RootElement.GetProperty("field").GetString());
    }

    // US-008-USR — al inactivar a un usuario, su sesión abierta se corta de inmediato
    [Fact]
    public async Task Deactivating_A_User_Cuts_Their_Session()
    {
        using var factory = new TestWebAppFactory();
        factory.SeedUser(AdminEmail, Pwd, RoleName.Admin);
        var targetId = factory.SeedUser("target@cidenet.com.co", Pwd, RoleName.Editor);

        var admin = await LoggedInAsync(factory, AdminEmail, Pwd);
        var target = await LoggedInAsync(factory, "target@cidenet.com.co", Pwd);

        // La sesión del target funciona antes de inactivarlo.
        Assert.Equal(HttpStatusCode.OK, (await target.GetAsync("/api/me")).StatusCode);

        var deactivate = await admin.PatchAsJsonAsync($"/api/users/{targetId}/status", new { status = "Inactive" });
        Assert.Equal(HttpStatusCode.NoContent, deactivate.StatusCode);

        // Tras inactivarlo, su siguiente petición es rechazada.
        Assert.Equal(HttpStatusCode.Unauthorized, (await target.GetAsync("/api/me")).StatusCode);
    }
}
