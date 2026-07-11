using Application.Auth;
using Domain.Roles;
using Domain.Users;

namespace Api.Tests.Application;

/// <summary>
/// Tests de la Iteración 4. Traducen los escenarios de US-017-AUTH (login) y
/// US-008-USR (usuario inactivo/borrado no puede autenticarse).
/// </summary>
public class AuthServiceTests
{
    private const string Password = "S3gur@Clave2026";
    private static readonly DateTime Now = new(2026, 7, 11, 10, 0, 0, DateTimeKind.Utc);

    private static (AuthService auth, InMemoryUserRepository users, InMemorySessionRepository sessionRepo, SessionService sessions, FakePasswordHasher hasher, FakeClock clock) Build()
    {
        var users = new InMemoryUserRepository();
        var hasher = new FakePasswordHasher();
        var sessionRepo = new InMemorySessionRepository();
        var clock = new FakeClock(Now);
        var sessions = new SessionService(sessionRepo, clock);
        var throttle = new LoginThrottleService(new InMemoryLoginThrottleRepository(), clock);
        var auth = new AuthService(users, hasher, sessions, throttle);
        return (auth, users, sessionRepo, sessions, hasher, clock);
    }

    private static User AddUser(InMemoryUserRepository users, FakePasswordHasher hasher, UserStatus status = UserStatus.Active, bool mustChange = false)
    {
        var role = new Role(RoleName.Editor);
        var user = User.Create("ana.gomez@cidenet.com.co", hasher.Hash(Password), role, "Ana", null, "Gomez", mustChange);
        if (status == UserStatus.Inactive)
        {
            user.Deactivate();
        }
        else if (status == UserStatus.Deleted)
        {
            user.Delete();
        }

        users.Users.Add(user);
        return user;
    }

    // US-017-AUTH — Scenario: Iniciar sesión con credenciales correctas
    [Fact]
    public async Task Login_With_Valid_Credentials_Creates_Session()
    {
        var (auth, users, sessionRepo, _, hasher, _) = Build();
        AddUser(users, hasher);

        var result = await auth.LoginAsync("ana.gomez@cidenet.com.co", Password);

        Assert.True(result.Succeeded);
        Assert.NotNull(result.SessionToken);
        Assert.Single(sessionRepo.Sessions);
        Assert.False(result.MustChangePassword);
    }

    // US-017-AUTH — Scenario: Rechazar credenciales inválidas con mensaje genérico
    [Fact]
    public async Task Login_With_Wrong_Password_Fails_With_Generic_Message()
    {
        var (auth, users, sessionRepo, _, hasher, _) = Build();
        AddUser(users, hasher);

        var result = await auth.LoginAsync("ana.gomez@cidenet.com.co", "WrongPass123!");

        Assert.False(result.Succeeded);
        Assert.Equal(AuthService.InvalidCredentialsMessage, result.Error);
        Assert.Empty(sessionRepo.Sessions);
    }

    // US-008-USR / US-017-AUTH — Scenario Outline: estados que no pueden iniciar sesión
    [Theory]
    [InlineData(UserStatus.Inactive)]
    [InlineData(UserStatus.Deleted)]
    public async Task Login_Fails_For_Inactive_Or_Deleted_User(UserStatus status)
    {
        var (auth, users, sessionRepo, _, hasher, _) = Build();
        AddUser(users, hasher, status);

        var result = await auth.LoginAsync("ana.gomez@cidenet.com.co", Password);

        Assert.False(result.Succeeded);
        Assert.Equal(AuthService.InvalidCredentialsMessage, result.Error);
        Assert.Empty(sessionRepo.Sessions);
    }

    // US-017-AUTH — el mensaje genérico no revela si el email existe
    [Fact]
    public async Task Login_With_Unknown_Email_Uses_Same_Generic_Message()
    {
        var (auth, _, _, _, _, _) = Build();

        var result = await auth.LoginAsync("noexiste@cidenet.com.co", Password);

        Assert.False(result.Succeeded);
        Assert.Equal(AuthService.InvalidCredentialsMessage, result.Error);
    }

    // US-017-AUTH — Scenario: Una nueva sesión cierra la anterior (sesión única)
    [Fact]
    public async Task New_Login_Invalidates_Previous_Session()
    {
        var (auth, users, sessionRepo, sessions, hasher, _) = Build();
        AddUser(users, hasher);

        var first = await auth.LoginAsync("ana.gomez@cidenet.com.co", Password);
        var second = await auth.LoginAsync("ana.gomez@cidenet.com.co", Password);

        Assert.NotEqual(first.SessionToken, second.SessionToken);
        Assert.Single(sessionRepo.Sessions);
        Assert.Null(await sessions.ValidateAsync(first.SessionToken!.Value));
        Assert.NotNull(await sessions.ValidateAsync(second.SessionToken!.Value));
    }

    // US-017-AUTH — Scenario: Cambio de contraseña obligatorio con contraseña temporal
    [Fact]
    public async Task Login_Flags_MustChangePassword_For_Temporary_Credentials()
    {
        var (auth, users, _, _, hasher, _) = Build();
        AddUser(users, hasher, mustChange: true);

        var result = await auth.LoginAsync("ana.gomez@cidenet.com.co", Password);

        Assert.True(result.Succeeded);
        Assert.True(result.MustChangePassword);
    }
}
