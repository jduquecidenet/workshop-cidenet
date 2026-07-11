using Application.Abstractions;
using Domain.Roles;
using Domain.Users;
using Infrastructure.Persistence;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Hosting;

namespace Api.Tests.Integration;

/// <summary>
/// Fábrica de la API para tests de integración: entorno Testing, base InMemory aislada por
/// instancia, reloj controlable (<see cref="Clock"/>) y datos sembrados. Permite añadir
/// usuarios de prueba con contraseña conocida.
/// </summary>
public class TestWebAppFactory : WebApplicationFactory<Program>
{
    private readonly string _dbName = "it-tests-" + Guid.NewGuid();

    // Proveedor interno de EF aislado para InMemory: evita el choque con el proveedor Npgsql
    // que registra la app ("Only a single database provider can be registered").
    private readonly IServiceProvider _efInMemoryProvider =
        new ServiceCollection().AddEntityFrameworkInMemoryDatabase().BuildServiceProvider();

    public TestClock Clock { get; } = new(new DateTime(2026, 7, 11, 10, 0, 0, DateTimeKind.Utc));

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment("Testing");

        builder.ConfigureServices(services =>
        {
            var toRemove = services
                .Where(d => d.ServiceType == typeof(DbContextOptions<AppDbContext>) || d.ServiceType == typeof(AppDbContext))
                .ToList();
            foreach (var d in toRemove)
            {
                services.Remove(d);
            }

            services.AddDbContext<AppDbContext>((_, options) =>
                options.UseInMemoryDatabase(_dbName).UseInternalServiceProvider(_efInMemoryProvider));

            services.RemoveAll<IClock>();
            services.AddSingleton<IClock>(Clock);
        });
    }

    /// <summary>Crea la base y la siembra (roles/matriz/admin). Idempotente.</summary>
    public void EnsureSeeded()
    {
        using var scope = Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        db.Database.EnsureCreated();
        DatabaseSeeder.SeedAsync(db).GetAwaiter().GetResult();
    }

    /// <summary>Cliente HTTP con manejo de cookies (para arrastrar la cookie de sesión).</summary>
    public HttpClient NewClient() =>
        CreateClient(new WebApplicationFactoryClientOptions { HandleCookies = true });

    /// <summary>Añade un usuario de prueba con contraseña conocida (hasheada con el hasher real).</summary>
    public Guid SeedUser(string email, string password, RoleName roleName, UserStatus status = UserStatus.Active, bool mustChangePassword = false)
    {
        EnsureSeeded();
        using var scope = Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        var hasher = scope.ServiceProvider.GetRequiredService<IPasswordHasher>();

        var role = db.Roles.First(r => r.Name == roleName);
        var user = User.Create(email, hasher.Hash(password), role, "Test", null, "User", mustChangePassword);
        if (status == UserStatus.Inactive)
        {
            user.Deactivate();
        }
        else if (status == UserStatus.Deleted)
        {
            user.Delete();
        }

        db.Users.Add(user);
        db.SaveChanges();
        return user.Id;
    }
}
