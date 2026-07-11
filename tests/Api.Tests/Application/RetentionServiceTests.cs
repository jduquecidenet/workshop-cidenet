using Application.Maintenance;
using Domain.Auditing;
using Domain.Roles;
using Domain.Users;
using Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Api.Tests.Application;

/// <summary>
/// Tests de la rutina de retención (US-014-MNT): los logs de auditoría se purgan tras 12 meses,
/// mientras que los usuarios borrados se conservan indefinidamente.
/// </summary>
public class RetentionServiceTests
{
    private static readonly DateTime Now = new(2026, 7, 11, 10, 0, 0, DateTimeKind.Utc);

    private static AppDbContext NewContext()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;
        return new AppDbContext(options);
    }

    [Fact]
    public async Task Purges_Audit_Entries_Older_Than_12_Months_And_Keeps_Recent()
    {
        using var db = NewContext();
        db.AuditEntries.Add(new AuditEntry(null, null, AuditActions.UserCreated, null, Now.AddDays(-400))); // viejo
        db.AuditEntries.Add(new AuditEntry(null, null, AuditActions.UserUpdated, null, Now.AddDays(-10)));  // reciente
        await db.SaveChangesAsync();

        var service = new RetentionService(new EfMaintenanceRepository(db), new FakeClock(Now));
        var purged = await service.PurgeExpiredAsync();

        Assert.Equal(1, purged);
        var remaining = await db.AuditEntries.ToListAsync();
        Assert.Single(remaining);
        Assert.Equal(AuditActions.UserUpdated, remaining[0].Action);
    }

    [Fact]
    public async Task Keeps_Deleted_Users_Indefinitely()
    {
        using var db = NewContext();
        var role = new Role(RoleName.Editor);
        db.Roles.Add(role);
        var user = User.Create("ana.gomez@cidenet.com.co", "hash", role, "Ana", null, "Gomez");
        user.Delete();
        db.Users.Add(user);
        // Una entrada de auditoría vieja para forzar que la purga haga algo.
        db.AuditEntries.Add(new AuditEntry(null, null, AuditActions.UserDeleted, null, Now.AddDays(-400)));
        await db.SaveChangesAsync();

        var service = new RetentionService(new EfMaintenanceRepository(db), new FakeClock(Now));
        await service.PurgeExpiredAsync();

        var users = await db.Users.ToListAsync();
        Assert.Single(users);
        Assert.Equal(UserStatus.Deleted, users[0].Status);
    }
}
