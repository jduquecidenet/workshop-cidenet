using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Domain.Roles;
using Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace Api.Tests.Integration;

/// <summary>
/// Tests de integración de la Iteración 9: ver/editar la matriz de permisos (US-005, US-006),
/// roles inmutables (US-012) y registro en el log de auditoría (US-011).
/// </summary>
public class PermissionsRolesAuditTests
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

    private static async Task<JsonElement> ReadJsonAsync(HttpResponseMessage response)
    {
        var stream = await response.Content.ReadAsStreamAsync();
        using var doc = await JsonDocument.ParseAsync(stream);
        return doc.RootElement.Clone();
    }

    private static async Task<int> AuditCountAsync(TestWebAppFactory factory, string action)
    {
        using var scope = factory.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        return await db.AuditEntries.CountAsync(e => e.Action == action);
    }

    // ---------- Matriz de permisos (US-005) ----------

    [Fact]
    public async Task Admin_Can_View_Permission_Matrix()
    {
        using var factory = new TestWebAppFactory();
        factory.SeedUser(AdminEmail, Pwd, RoleName.Admin);
        var client = await LoggedInAsync(factory, AdminEmail, Pwd);

        var response = await client.GetAsync("/api/permissions");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var json = await ReadJsonAsync(response);
        Assert.Equal(12, json.GetArrayLength()); // 3 roles x 4 recursos
    }

    [Fact]
    public async Task Editor_Can_View_Permission_Matrix()
    {
        using var factory = new TestWebAppFactory();
        factory.SeedUser("editor@cidenet.com.co", Pwd, RoleName.Editor);
        var client = await LoggedInAsync(factory, "editor@cidenet.com.co", Pwd);

        var response = await client.GetAsync("/api/permissions");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }

    [Fact]
    public async Task Viewer_Cannot_View_Permission_Matrix_403()
    {
        using var factory = new TestWebAppFactory();
        factory.SeedUser("viewer@cidenet.com.co", Pwd, RoleName.Viewer);
        var client = await LoggedInAsync(factory, "viewer@cidenet.com.co", Pwd);

        var response = await client.GetAsync("/api/permissions");

        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
    }

    // ---------- Editar permisos (US-006) ----------

    [Fact]
    public async Task Admin_Can_Toggle_Editor_Permission()
    {
        using var factory = new TestWebAppFactory();
        factory.SeedUser(AdminEmail, Pwd, RoleName.Admin);
        var client = await LoggedInAsync(factory, AdminEmail, Pwd);

        var put = await client.PutAsJsonAsync("/api/permissions", new
        {
            role = "Editor",
            resource = "Reports",
            action = "Delete",
            allowed = false,
        });
        Assert.Equal(HttpStatusCode.NoContent, put.StatusCode);

        var matrix = await ReadJsonAsync(await client.GetAsync("/api/permissions"));
        var editorReports = matrix.EnumerateArray()
            .First(p => p.GetProperty("role").GetString() == "Editor" && p.GetProperty("resource").GetString() == "Reports");
        Assert.False(editorReports.GetProperty("canDelete").GetBoolean());
    }

    [Fact]
    public async Task Cannot_Edit_Admin_Column()
    {
        using var factory = new TestWebAppFactory();
        factory.SeedUser(AdminEmail, Pwd, RoleName.Admin);
        var client = await LoggedInAsync(factory, AdminEmail, Pwd);

        var put = await client.PutAsJsonAsync("/api/permissions", new
        {
            role = "Admin",
            resource = "Users",
            action = "Delete",
            allowed = false,
        });

        Assert.Equal(HttpStatusCode.Conflict, put.StatusCode);
    }

    [Fact]
    public async Task Editor_Cannot_Edit_Permissions_403()
    {
        using var factory = new TestWebAppFactory();
        factory.SeedUser("editor@cidenet.com.co", Pwd, RoleName.Editor);
        var client = await LoggedInAsync(factory, "editor@cidenet.com.co", Pwd);

        var put = await client.PutAsJsonAsync("/api/permissions", new
        {
            role = "Viewer",
            resource = "Reports",
            action = "Read",
            allowed = false,
        });

        Assert.Equal(HttpStatusCode.Forbidden, put.StatusCode);
    }

    // ---------- Roles inmutables (US-012) ----------

    [Fact]
    public async Task Admin_Can_List_Roles()
    {
        using var factory = new TestWebAppFactory();
        factory.SeedUser(AdminEmail, Pwd, RoleName.Admin);
        var client = await LoggedInAsync(factory, AdminEmail, Pwd);

        var response = await client.GetAsync("/api/roles");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var json = await ReadJsonAsync(response);
        Assert.Equal(3, json.GetArrayLength());
    }

    [Fact]
    public async Task Cannot_Create_Role()
    {
        using var factory = new TestWebAppFactory();
        factory.SeedUser(AdminEmail, Pwd, RoleName.Admin);
        var client = await LoggedInAsync(factory, AdminEmail, Pwd);

        var response = await client.PostAsJsonAsync("/api/roles", new { name = "SuperAdmin" });

        Assert.False(response.IsSuccessStatusCode); // no existe forma de crear roles
    }

    [Fact]
    public async Task Cannot_Delete_Role()
    {
        using var factory = new TestWebAppFactory();
        factory.SeedUser(AdminEmail, Pwd, RoleName.Admin);
        var client = await LoggedInAsync(factory, AdminEmail, Pwd);

        var response = await client.DeleteAsync($"/api/roles/{Guid.NewGuid()}");

        Assert.False(response.IsSuccessStatusCode); // no existe forma de eliminar roles
    }

    // ---------- Auditoría (US-011) ----------

    [Fact]
    public async Task Creating_User_Records_Audit_Entry()
    {
        using var factory = new TestWebAppFactory();
        factory.SeedUser(AdminEmail, Pwd, RoleName.Admin);
        var client = await LoggedInAsync(factory, AdminEmail, Pwd);

        var before = await AuditCountAsync(factory, "UserCreated");
        var create = await client.PostAsJsonAsync("/api/users", new
        {
            firstName = "Ana",
            secondName = (string?)null,
            lastName = "Gomez",
            email = "ana.gomez@cidenet.com.co",
            password = Pwd,
            passwordConfirmation = Pwd,
            role = "Editor",
        });
        Assert.Equal(HttpStatusCode.Created, create.StatusCode);

        Assert.Equal(before + 1, await AuditCountAsync(factory, "UserCreated"));
    }

    [Fact]
    public async Task Changing_Permission_Records_Audit_Entry()
    {
        using var factory = new TestWebAppFactory();
        factory.SeedUser(AdminEmail, Pwd, RoleName.Admin);
        var client = await LoggedInAsync(factory, AdminEmail, Pwd);

        var before = await AuditCountAsync(factory, "PermissionChanged");
        var put = await client.PutAsJsonAsync("/api/permissions", new
        {
            role = "Viewer",
            resource = "Reports",
            action = "Read",
            allowed = false,
        });
        Assert.Equal(HttpStatusCode.NoContent, put.StatusCode);

        Assert.Equal(before + 1, await AuditCountAsync(factory, "PermissionChanged"));
    }
}
