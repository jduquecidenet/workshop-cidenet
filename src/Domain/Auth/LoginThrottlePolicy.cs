namespace Domain.Auth;

/// <summary>
/// Política de bloqueo por intentos fallidos (US-013): 5 intentos fallidos en 5 minutos
/// bloquean la cuenta durante 15 minutos.
/// </summary>
public static class LoginThrottlePolicy
{
    public const int MaxFailedAttempts = 5;
    public static readonly TimeSpan FailureWindow = TimeSpan.FromMinutes(5);
    public static readonly TimeSpan LockoutDuration = TimeSpan.FromMinutes(15);
}
