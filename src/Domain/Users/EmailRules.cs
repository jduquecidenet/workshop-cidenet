using System.Text.RegularExpressions;

namespace Domain.Users;

/// <summary>
/// Reglas de email del sistema: formato válido y dominio permitido único (@cidenet.com.co).
/// El dominio queda fijo en código por ahora (decisión CFG del discovery).
/// </summary>
public static partial class EmailRules
{
    public const string AllowedDomain = "cidenet.com.co";

    public static bool IsValidFormat(string email)
    {
        if (string.IsNullOrWhiteSpace(email))
        {
            return false;
        }

        return EmailFormatRegex().IsMatch(email);
    }

    public static bool HasAllowedDomain(string email) =>
        !string.IsNullOrWhiteSpace(email)
        && email.Trim().ToLowerInvariant().EndsWith("@" + AllowedDomain, StringComparison.Ordinal);

    [GeneratedRegex(@"^[^@\s]+@[^@\s]+\.[^@\s]+$")]
    private static partial Regex EmailFormatRegex();
}
