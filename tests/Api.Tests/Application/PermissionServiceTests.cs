using Domain.Permissions;
using Domain.Roles;
using Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Api.Tests.Application;

/// <summary>
/// Tests de autorización por rol basada en la matriz de permisos (US-010-SEC). Verifican que
/// el servidor decide según el rol y la matriz sembrada, no según lo que la UI muestre.
/// </summary>
public class PermissionServiceTests
{
    private static async Task<EfPermissionService> BuildSeededAsync()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;
        var db = new AppDbContext(options);
        await DatabaseSeeder.SeedAsync(db);
        return new EfPermissionService(db);
    }

    [Theory]
    [InlineData(RoleName.Admin, Resource.Users, PermissionAction.Delete, true)]
    [InlineData(RoleName.Editor, Resource.Users, PermissionAction.Read, true)]
    [InlineData(RoleName.Editor, Resource.Users, PermissionAction.Delete, false)]
    [InlineData(RoleName.Viewer, Resource.Users, PermissionAction.Read, false)]
    [InlineData(RoleName.Editor, Resource.Reports, PermissionAction.Create, true)]
    [InlineData(RoleName.Viewer, Resource.Reports, PermissionAction.Read, true)]
    public async Task IsAllowed_Reflects_The_Base_Matrix(RoleName role, Resource resource, PermissionAction action, bool expected)
    {
        var service = await BuildSeededAsync();

        var allowed = await service.IsAllowedAsync(role, resource, action);

        Assert.Equal(expected, allowed);
    }
}
