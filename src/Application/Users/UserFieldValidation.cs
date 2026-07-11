using Application.Common;
using Domain.Users;

namespace Application.Users;

/// <summary>Validaciones de campos de usuario compartidas entre crear y editar.</summary>
public static class UserFieldValidation
{
    public static void ValidateNames(string firstName, string? secondName, string lastName)
    {
        if (!NameRules.IsValid(firstName))
        {
            throw new ValidationException("firstName", "El nombre no es válido: no se permiten caracteres especiales.");
        }

        if (!NameRules.IsValid(lastName))
        {
            throw new ValidationException("lastName", "El apellido no es válido: no se permiten caracteres especiales.");
        }

        if (!string.IsNullOrWhiteSpace(secondName) && !NameRules.IsValid(secondName))
        {
            throw new ValidationException("secondName", "El segundo nombre no es válido: no se permiten caracteres especiales.");
        }
    }

    public static string ValidateAndNormalizeEmail(string rawEmail)
    {
        var normalized = User.NormalizeEmail(rawEmail);

        if (!EmailRules.IsValidFormat(normalized))
        {
            throw new ValidationException("email", "El email no tiene un formato válido.");
        }

        if (!EmailRules.HasAllowedDomain(normalized))
        {
            throw new ValidationException("email", $"El email debe pertenecer al dominio @{EmailRules.AllowedDomain}.");
        }

        return normalized;
    }

    public static string? NormalizeSecondName(string? secondName) =>
        string.IsNullOrWhiteSpace(secondName) ? null : secondName.Trim();
}
