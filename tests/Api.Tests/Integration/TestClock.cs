using Application.Abstractions;

namespace Api.Tests.Integration;

/// <summary>Reloj controlable para los tests de integración (expiración de sesión determinista).</summary>
public class TestClock : IClock
{
    public TestClock(DateTime now)
    {
        UtcNow = now;
    }

    public DateTime UtcNow { get; set; }

    public void Advance(TimeSpan by) => UtcNow = UtcNow.Add(by);
}
