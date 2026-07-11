using Application.Auth;
using Domain.Sessions;

namespace Api.Tests.Application;

/// <summary>
/// Tests de sesión (Iteración 4): expiración por inactividad de 15 min con renovación
/// deslizante, sesión única y logout. Escenarios de US-017-AUTH.
/// </summary>
public class SessionServiceTests
{
    private static readonly DateTime Now = new(2026, 7, 11, 10, 0, 0, DateTimeKind.Utc);

    private static (SessionService sessions, InMemorySessionRepository repo, FakeClock clock) Build()
    {
        var repo = new InMemorySessionRepository();
        var clock = new FakeClock(Now);
        return (new SessionService(repo, clock), repo, clock);
    }

    [Fact]
    public async Task Create_Stores_Session_For_User()
    {
        var (sessions, repo, _) = Build();
        var userId = Guid.NewGuid();

        var session = await sessions.CreateAsync(userId);

        Assert.Single(repo.Sessions);
        Assert.Equal(userId, session.UserId);
        Assert.Equal(Now, session.LastActivityAt);
    }

    [Fact]
    public async Task Session_Is_Valid_Within_Inactivity_Window_And_Refreshes()
    {
        var (sessions, _, clock) = Build();
        var session = await sessions.CreateAsync(Guid.NewGuid());

        clock.Advance(TimeSpan.FromMinutes(10));
        var validated = await sessions.ValidateAsync(session.Token);

        Assert.NotNull(validated);
        Assert.Equal(clock.UtcNow, validated!.LastActivityAt); // renovación deslizante
    }

    [Fact]
    public async Task Session_Expires_After_15_Minutes_Of_Inactivity()
    {
        var (sessions, repo, clock) = Build();
        var session = await sessions.CreateAsync(Guid.NewGuid());

        clock.Advance(TimeSpan.FromMinutes(16));
        var validated = await sessions.ValidateAsync(session.Token);

        Assert.Null(validated);
        Assert.Empty(repo.Sessions); // la sesión expirada se elimina
    }

    [Fact]
    public async Task Activity_Keeps_Session_Alive_Beyond_The_First_Window()
    {
        var (sessions, _, clock) = Build();
        var session = await sessions.CreateAsync(Guid.NewGuid());

        clock.Advance(TimeSpan.FromMinutes(10));
        await sessions.ValidateAsync(session.Token); // renueva actividad
        clock.Advance(TimeSpan.FromMinutes(10));
        var validated = await sessions.ValidateAsync(session.Token);

        Assert.NotNull(validated); // sigue viva porque la actividad reinició la ventana
    }

    [Fact]
    public async Task Create_For_Same_User_Invalidates_Previous_Session()
    {
        var (sessions, repo, _) = Build();
        var userId = Guid.NewGuid();

        var first = await sessions.CreateAsync(userId);
        var second = await sessions.CreateAsync(userId);

        Assert.Single(repo.Sessions);
        Assert.Null(await sessions.ValidateAsync(first.Token));
        Assert.NotNull(await sessions.ValidateAsync(second.Token));
    }

    [Fact]
    public async Task Logout_Invalidates_Session()
    {
        var (sessions, repo, _) = Build();
        var session = await sessions.CreateAsync(Guid.NewGuid());

        await sessions.LogoutAsync(session.Token);

        Assert.Empty(repo.Sessions);
        Assert.Null(await sessions.ValidateAsync(session.Token));
    }
}
