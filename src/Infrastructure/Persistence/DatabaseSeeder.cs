using Domain.Permissions;
using Domain.Roles;
using Domain.Users;
using Infrastructure.Security;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Persistence;

/// <summary>
/// Siembra los datos de referencia del sistema: los 3 roles base, la matriz de
/// permisos base (del brief) y el primer Admin (US-019-AUTH). Es idempotente:
/// correrlo varias veces no duplica datos ni crea un segundo Admin por defecto.
/// </summary>
public static class DatabaseSeeder
{
    public const string DefaultAdminEmail = "admin@cidenet.com.co";

    // Contraseña inicial del Admin sembrado. Debe cambiarse obligatoriamente en el primer
    // login (US-019-AUTH). Se almacena hasheada, nunca en texto plano (US-009-SEC).
    public const string DefaultAdminPassword = "Camb!ame2026";
    private static readonly BcryptPasswordHasher Hasher = new();

    public static async Task SeedAsync(AppDbContext db)
    {
        await SeedRolesAsync(db);
        await SeedPermissionMatrixAsync(db);
        await SeedFirstAdminAsync(db);
        await db.SaveChangesAsync();
    }

    private static async Task SeedRolesAsync(AppDbContext db)
    {
        foreach (var name in Enum.GetValues<RoleName>())
        {
            var exists = await db.Roles.AnyAsync(r => r.Name == name);
            if (!exists)
            {
                db.Roles.Add(new Role(name));
            }
        }

        await db.SaveChangesAsync();
    }

    private static async Task SeedPermissionMatrixAsync(AppDbContext db)
    {
        foreach (var permission in BasePermissionMatrix())
        {
            var exists = await db.Permissions.AnyAsync(
                p => p.Role == permission.Role && p.Resource == permission.Resource);
            if (!exists)
            {
                db.Permissions.Add(permission);
            }
        }

        await db.SaveChangesAsync();
    }

    private static async Task SeedFirstAdminAsync(AppDbContext db)
    {
        var adminExists = await db.Users.AnyAsync(u => u.Role.Name == RoleName.Admin);
        if (adminExists)
        {
            return;
        }

        var adminRole = await db.Roles.FirstAsync(r => r.Name == RoleName.Admin);
        var admin = User.Create(
            DefaultAdminEmail,
            Hasher.Hash(DefaultAdminPassword),
            adminRole,
            firstName: "System",
            lastName: "Admin",
            mustChangePassword: true);

        db.Users.Add(admin);
    }

    /// <summary>Matriz de permisos base, tal como la define el brief.</summary>
    private static IEnumerable<Permission> BasePermissionMatrix()
    {
        // Admin: CRUD sobre todos los recursos.
        foreach (var resource in Enum.GetValues<Resource>())
        {
            yield return Permission.Crud(RoleName.Admin, resource);
        }

        // Editor: R sobre users/roles/permissions; CRUD sobre reports.
        yield return Permission.ReadOnly(RoleName.Editor, Resource.Users);
        yield return Permission.ReadOnly(RoleName.Editor, Resource.Roles);
        yield return Permission.ReadOnly(RoleName.Editor, Resource.Permissions);
        yield return Permission.Crud(RoleName.Editor, Resource.Reports);

        // Viewer: sin acceso a users/roles/permissions; R sobre reports.
        yield return Permission.None(RoleName.Viewer, Resource.Users);
        yield return Permission.None(RoleName.Viewer, Resource.Roles);
        yield return Permission.None(RoleName.Viewer, Resource.Permissions);
        yield return Permission.ReadOnly(RoleName.Viewer, Resource.Reports);
    }
}
