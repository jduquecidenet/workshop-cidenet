namespace Application.Abstractions;

/// <summary>Reloj del sistema. Abstraído para poder testear el tiempo de forma determinista.</summary>
public interface IClock
{
    DateTime UtcNow { get; }
}
