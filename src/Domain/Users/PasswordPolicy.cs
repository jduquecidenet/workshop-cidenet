namespace Domain.Users;

public enum PasswordStrength
{
    Weak,
    Medium,
    Secure,
    VerySecure,
}

/// <summary>
/// Política de contraseñas: longitud mínima y fortaleza. Una contraseña es aceptable
/// si tiene al menos <see cref="MinLength"/> caracteres y fortaleza "Seguro" o superior.
/// </summary>
public static class PasswordPolicy
{
    public const int MinLength = 8;

    public static PasswordStrength Evaluate(string password)
    {
        password ??= string.Empty;

        var hasLower = password.Any(char.IsLower);
        var hasUpper = password.Any(char.IsUpper);
        var hasDigit = password.Any(char.IsDigit);
        var hasSymbol = password.Any(c => !char.IsLetterOrDigit(c));

        var classes = (hasLower ? 1 : 0) + (hasUpper ? 1 : 0) + (hasDigit ? 1 : 0) + (hasSymbol ? 1 : 0);

        return classes switch
        {
            >= 4 => PasswordStrength.VerySecure,
            3 => PasswordStrength.Secure,
            2 => PasswordStrength.Medium,
            _ => PasswordStrength.Weak,
        };
    }

    public static bool HasMinLength(string password) => (password ?? string.Empty).Length >= MinLength;

    public static bool IsAcceptable(string password) =>
        HasMinLength(password) && Evaluate(password) >= PasswordStrength.Secure;
}
