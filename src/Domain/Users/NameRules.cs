using System.Text.RegularExpressions;

namespace Domain.Users;

/// <summary>
/// Reglas para los campos de nombre: letras (incluidas acentuadas), espacios, apóstrofos
/// y guiones. No se aceptan dígitos ni caracteres especiales (regla del discovery).
/// </summary>
public static partial class NameRules
{
    public static bool IsValid(string name) =>
        !string.IsNullOrWhiteSpace(name) && NameRegex().IsMatch(name.Trim());

    [GeneratedRegex(@"^[\p{L} '\-]+$")]
    private static partial Regex NameRegex();
}
