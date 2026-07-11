using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Domain.Roles;
using Domain.Users;

namespace Api.Tests.Integration;

/// <summary>
/// Tests de integración de la Iteración 6: listado/búsqueda/filtros de usuarios (US-002) y
/// edición (US-003), incluyendo la autorización server-side por rol (US-010-SEC):
/// Viewer no lista, Editor no edita.
/// </summary>
public class UsersEndpointsTests
{
    private const string Pwd = "S3gur@Clave2026";

    private static object Login(string email, string password) => new { email, password };

    private static async Task<HttpClient> LoggedInClientAsync(TestWebAppFactory factory, string email, string password)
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

    // ---------- Listado (US-002) ----------

    // US-002 — la tabla muestra máximo 25 por página
    [Fact]
    public async Task List_Returns_At_Most_25_Per_Page()
    {
        using var factory = new TestWebAppFactory();
        factory.SeedUser("admin.op@cidenet.com.co", Pwd, RoleName.Admin);
        for (var i = 0; i < 25; i++)
        {
            factory.SeedUser($"user{i:00}@cidenet.com.co", Pwd, RoleName.Editor);
        }

        var client = await LoggedInClientAsync(factory, "admin.op@cidenet.com.co", Pwd);
        var response = await client.GetAsync("/api/users");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var json = await ReadJsonAsync(response);
        Assert.Equal(25, json.GetProperty("items").GetArrayLength());
        Assert.Equal(25, json.GetProperty("pageSize").GetInt32());
        Assert.True(json.GetProperty("total").GetInt32() > 25);
    }

    // US-002 — Editor puede ver el listado (permiso de lectura sobre users)
    [Fact]
    public async Task Editor_Can_List_Users()
    {
        using var factory = new TestWebAppFactory();
        factory.SeedUser("editor@cidenet.com.co", Pwd, RoleName.Editor);
        var client = await LoggedInClientAsync(factory, "editor@cidenet.com.co", Pwd);

        var response = await client.GetAsync("/api/users");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }

    // US-010-SEC / US-002 — Viewer no puede acceder al listado (403)
    [Fact]
    public async Task Viewer_Cannot_List_Users_403()
    {
        using var factory = new TestWebAppFactory();
        factory.SeedUser("viewer@cidenet.com.co", Pwd, RoleName.Viewer);
        var client = await LoggedInClientAsync(factory, "viewer@cidenet.com.co", Pwd);

        var response = await client.GetAsync("/api/users");

        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
    }

    // US-010-SEC — sin sesión, el listado se rechaza (401)
    [Fact]
    public async Task List_Without_Session_Returns_401()
    {
        using var factory = new TestWebAppFactory();
        factory.EnsureSeeded();
        var client = factory.NewClient();

        var response = await client.GetAsync("/api/users");

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    // US-002 — búsqueda parcial insensible a mayúsculas
    [Fact]
    public async Task Search_Matches_Partial_Case_Insensitive()
    {
        using var factory = new TestWebAppFactory();
        factory.SeedUser("admin.op@cidenet.com.co", Pwd, RoleName.Admin);
        factory.SeedUser("juan.perez@cidenet.com.co", Pwd, RoleName.Editor);
        factory.SeedUser("maria.lopez@cidenet.com.co", Pwd, RoleName.Viewer);
        var client = await LoggedInClientAsync(factory, "admin.op@cidenet.com.co", Pwd);

        var response = await client.GetAsync("/api/users?search=JUAN");

        var json = await ReadJsonAsync(response);
        var items = json.GetProperty("items");
        Assert.Equal(1, items.GetArrayLength());
        Assert.Contains("juan.perez@cidenet.com.co", items[0].GetProperty("email").GetString());
    }

    // US-002 — filtros de rol y estado combinados
    [Fact]
    public async Task Filter_By_Role_And_Status_Combined()
    {
        using var factory = new TestWebAppFactory();
        factory.SeedUser("admin.op@cidenet.com.co", Pwd, RoleName.Admin);
        factory.SeedUser("editor.active@cidenet.com.co", Pwd, RoleName.Editor);
        factory.SeedUser("editor.inactive@cidenet.com.co", Pwd, RoleName.Editor, UserStatus.Inactive);
        factory.SeedUser("viewer.active@cidenet.com.co", Pwd, RoleName.Viewer);
        var client = await LoggedInClientAsync(factory, "admin.op@cidenet.com.co", Pwd);

        var response = await client.GetAsync("/api/users?role=Editor&status=Active");

        var json = await ReadJsonAsync(response);
        var items = json.GetProperty("items");
        Assert.Equal(1, items.GetArrayLength());
        Assert.Equal("editor.active@cidenet.com.co", items[0].GetProperty("email").GetString());
    }

    // US-002 — un filtro sin coincidencias devuelve lista vacía (sin error)
    [Fact]
    public async Task Empty_Result_Returns_Empty_List()
    {
        using var factory = new TestWebAppFactory();
        factory.SeedUser("admin.op@cidenet.com.co", Pwd, RoleName.Admin);
        var client = await LoggedInClientAsync(factory, "admin.op@cidenet.com.co", Pwd);

        var response = await client.GetAsync("/api/users?search=noexistexyz");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var json = await ReadJsonAsync(response);
        Assert.Equal(0, json.GetProperty("items").GetArrayLength());
    }

    // ---------- Edición (US-003) ----------

    // US-003 — Admin edita los datos de un usuario
    [Fact]
    public async Task Admin_Can_Edit_User_Names()
    {
        using var factory = new TestWebAppFactory();
        factory.SeedUser("admin.op@cidenet.com.co", Pwd, RoleName.Admin);
        var targetId = factory.SeedUser("target@cidenet.com.co", Pwd, RoleName.Editor);
        var client = await LoggedInClientAsync(factory, "admin.op@cidenet.com.co", Pwd);

        var response = await client.PutAsJsonAsync($"/api/users/{targetId}", new
        {
            firstName = "Nuevo",
            secondName = (string?)null,
            lastName = "Apellido",
            email = "target@cidenet.com.co",
        });

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var json = await ReadJsonAsync(response);
        Assert.Equal("Nuevo", json.GetProperty("firstName").GetString());
        Assert.Equal("Editor", json.GetProperty("role").GetString()); // el rol no cambia
    }

    // US-003 — editar el email a uno ya usado por otro usuario se rechaza (400)
    [Fact]
    public async Task Edit_Rejects_Duplicate_Email()
    {
        using var factory = new TestWebAppFactory();
        factory.SeedUser("admin.op@cidenet.com.co", Pwd, RoleName.Admin);
        factory.SeedUser("otro@cidenet.com.co", Pwd, RoleName.Editor);
        var targetId = factory.SeedUser("target@cidenet.com.co", Pwd, RoleName.Editor);
        var client = await LoggedInClientAsync(factory, "admin.op@cidenet.com.co", Pwd);

        var response = await client.PutAsJsonAsync($"/api/users/{targetId}", new
        {
            firstName = "Target",
            secondName = (string?)null,
            lastName = "User",
            email = "otro@cidenet.com.co",
        });

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        var json = await ReadJsonAsync(response);
        Assert.Equal("email", json.GetProperty("field").GetString());
    }

    // US-010-SEC / US-003 — Editor no puede editar usuarios (403)
    [Fact]
    public async Task Editor_Cannot_Edit_User_403()
    {
        using var factory = new TestWebAppFactory();
        factory.SeedUser("editor@cidenet.com.co", Pwd, RoleName.Editor);
        var targetId = factory.SeedUser("target@cidenet.com.co", Pwd, RoleName.Viewer);
        var client = await LoggedInClientAsync(factory, "editor@cidenet.com.co", Pwd);

        var response = await client.PutAsJsonAsync($"/api/users/{targetId}", new
        {
            firstName = "X",
            secondName = (string?)null,
            lastName = "Y",
            email = "target@cidenet.com.co",
        });

        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
    }

    // US-003 — editar un usuario inexistente devuelve 404
    [Fact]
    public async Task Edit_NonExistent_User_Returns_404()
    {
        using var factory = new TestWebAppFactory();
        factory.SeedUser("admin.op@cidenet.com.co", Pwd, RoleName.Admin);
        var client = await LoggedInClientAsync(factory, "admin.op@cidenet.com.co", Pwd);

        var response = await client.PutAsJsonAsync($"/api/users/{Guid.NewGuid()}", new
        {
            firstName = "X",
            secondName = (string?)null,
            lastName = "Y",
            email = "nadie@cidenet.com.co",
        });

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }
}
