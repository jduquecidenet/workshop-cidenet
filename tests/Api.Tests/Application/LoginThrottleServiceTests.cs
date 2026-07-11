using Application.Auth;

namespace Api.Tests.Application;

/// <summary>
/// Tests del throttle de login (US-013): bloqueo temporal tras 5 intentos fallidos en 5 minutos,
/// expiración del bloqueo a los 15 minutos y reinicio tras un login exitoso.
/// </summary>
public class LoginThrottleServiceTests
{
    private const string Key = "ana.gomez@cidenet.com.co";
    private static readonly DateTime Now = new(2026, 7, 11, 10, 0, 0, DateTimeKind.Utc);

    private static (LoginThrottleService service, FakeClock clock) Build()
    {
        var clock = new FakeClock(Now);
        return (new LoginThrottleService(new InMemoryLoginThrottleRepository(), clock), clock);
    }

    private static async Task FailAsync(LoginThrottleService service, int times)
    {
        for (var i = 0; i < times; i++)
        {
            await service.RegisterFailureAsync(Key);
        }
    }

    [Fact]
    public async Task Not_Locked_Initially()
    {
        var (service, _) = Build();
        Assert.False(await service.IsLockedAsync(Key));
    }

    [Fact]
    public async Task Not_Locked_After_4_Failures()
    {
        var (service, _) = Build();
        await FailAsync(service, 4);
        Assert.False(await service.IsLockedAsync(Key));
    }

    [Fact]
    public async Task Locks_After_5_Failures_Within_Window()
    {
        var (service, _) = Build();
        await FailAsync(service, 5);
        Assert.True(await service.IsLockedAsync(Key));
    }

    [Fact]
    public async Task Failures_Outside_Window_Do_Not_Accumulate()
    {
        var (service, clock) = Build();
        await FailAsync(service, 4);
        clock.Advance(TimeSpan.FromMinutes(6)); // fuera de la ventana de 5 min
        await FailAsync(service, 1);
        Assert.False(await service.IsLockedAsync(Key));
    }

    [Fact]
    public async Task Lock_Expires_After_15_Minutes()
    {
        var (service, clock) = Build();
        await FailAsync(service, 5);
        Assert.True(await service.IsLockedAsync(Key));

        clock.Advance(TimeSpan.FromMinutes(16));
        Assert.False(await service.IsLockedAsync(Key));
    }

    [Fact]
    public async Task Success_Resets_Failures()
    {
        var (service, _) = Build();
        await FailAsync(service, 4);
        await service.RegisterSuccessAsync(Key);
        await FailAsync(service, 4);
        Assert.False(await service.IsLockedAsync(Key));
    }
}
