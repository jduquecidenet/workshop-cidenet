using Domain.Permissions;
using Domain.Roles;
using Domain.Users;
using Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Api.Tests.Domain;

/// <summary>
/// Tests de la Iteración 2 (modelo de dominio + esquema base + seed).
/// Traducen los escenarios Gherkin de US-019-AUTH (bootstrap del primer Admin)
/// y el Done-when "roles + matriz base existen".
/// </summary>
public class DatabaseSeederTests
{
    private static AppDbContext NewInMemoryContext()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;
        return new AppDbContext(options);
    }

    // US-019-AUTH — Scenario: El seed inicial crea el primer Admin
    [Fact]
    public async Task Seed_Creates_First_Admin_With_Password_Change_Pending()
    {
        using var db = NewInMemoryContext();

        await DatabaseSeeder.SeedAsync(db);

        var admins = db.Users.Where(u => u.Role.Name == RoleName.Admin).ToList();
        Assert.Single(admins);

        var admin = admins[0];
        Assert.Equal(UserStatus.Active, admin.Status);
        Assert.True(admin.MustChangePassword);
    }

    // US-019-AUTH — Scenario: El seed es idempotente
    [Fact]
    public async Task Seed_Is_Idempotent_Does_Not_Create_A_Second_Default_Admin()
    {
        using var db = NewInMemoryContext();

        await DatabaseSeeder.SeedAsync(db);
        await DatabaseSeeder.SeedAsync(db);

        var admins = db.Users.Where(u => u.Role.Name == RoleName.Admin).ToList();
        Assert.Single(admins);
    }

    // Done-when: los 3 roles base existen (catálogo fijo Admin/Editor/Viewer)
    [Fact]
    public async Task Seed_Creates_The_Three_Base_Roles()
    {
        using var db = NewInMemoryContext();

        await DatabaseSeeder.SeedAsync(db);

        var roleNames = db.Roles.Select(r => r.Name).OrderBy(n => n).ToList();
        Assert.Equal(
            new[] { RoleName.Admin, RoleName.Editor, RoleName.Viewer }.OrderBy(n => n).ToList(),
            roleNames);
    }

    // Done-when: la matriz de permisos base existe (según el brief)
    // Admin CRUD sobre todo; Editor R en users; Viewer nada en users; reports Editor CRUD, Viewer R.
    [Fact]
    public async Task Seed_Creates_Base_Permission_Matrix()
    {
        using var db = NewInMemoryContext();

        await DatabaseSeeder.SeedAsync(db);

        var adminUsers = Perm(db, RoleName.Admin, Resource.Users);
        Assert.True(adminUsers.CanCreate && adminUsers.CanRead && adminUsers.CanUpdate && adminUsers.CanDelete);

        var editorUsers = Perm(db, RoleName.Editor, Resource.Users);
        Assert.True(editorUsers.CanRead);
        Assert.False(editorUsers.CanCreate || editorUsers.CanUpdate || editorUsers.CanDelete);

        var viewerUsers = Perm(db, RoleName.Viewer, Resource.Users);
        Assert.False(viewerUsers.CanCreate || viewerUsers.CanRead || viewerUsers.CanUpdate || viewerUsers.CanDelete);

        var editorReports = Perm(db, RoleName.Editor, Resource.Reports);
        Assert.True(editorReports.CanCreate && editorReports.CanRead && editorReports.CanUpdate && editorReports.CanDelete);

        var viewerReports = Perm(db, RoleName.Viewer, Resource.Reports);
        Assert.True(viewerReports.CanRead);
        Assert.False(viewerReports.CanCreate || viewerReports.CanUpdate || viewerReports.CanDelete);
    }

    private static Permission Perm(AppDbContext db, RoleName role, Resource resource) =>
        db.Permissions.Single(p => p.Role == role && p.Resource == resource);
}
