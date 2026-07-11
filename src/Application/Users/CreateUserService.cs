using Application.Abstractions;
using Application.Common;
using Domain.Roles;
using Domain.Users;

namespace Application.Users;

/// <summary>
/// Caso de uso: crear un usuario (US-001). Orquesta las validaciones (usando las reglas
/// del dominio), la unicidad de email normalizado, la reactivación de usuarios borrados
/// (US-011-AUD) y el hasheo de la contraseña (US-009-SEC).
/// </summary>
public class CreateUserService
{
    private readonly IUserRepository _users;
    private readonly IRoleRepository _roles;
    private readonly IPasswordHasher _hasher;

    public CreateUserService(IUserRepository users, IRoleRepository roles, IPasswordHasher hasher)
    {
        _users = users;
        _roles = roles;
        _hasher = hasher;
    }

    public async Task<UserDto> CreateAsync(CreateUserCommand command)
    {
        ValidateNames(command);

        var role = await ResolveRoleAsync(command.Role);
        ValidatePasswordConfirmation(command);
        ValidatePasswordPolicy(command.Password);

        var email = ValidateAndNormalizeEmail(command.Email);

        var existing = await _users.FindByEmailAsync(email);
        var passwordHash = _hasher.Hash(command.Password);

        if (existing is not null)
        {
            if (existing.Status != UserStatus.Deleted)
            {
                throw new ValidationException("email", "Ya existe un usuario con este email.");
            }

            existing.Reactivate(command.FirstName.Trim(), NormalizeSecondName(command.SecondName), command.LastName.Trim(), passwordHash, role);
            await _users.SaveChangesAsync();
            return UserDto.From(existing);
        }

        var user = User.Create(
            email,
            passwordHash,
            role,
            command.FirstName.Trim(),
            NormalizeSecondName(command.SecondName),
            command.LastName.Trim());

        await _users.AddAsync(user);
        await _users.SaveChangesAsync();
        return UserDto.From(user);
    }

    private static void ValidateNames(CreateUserCommand command)
    {
        if (!NameRules.IsValid(command.FirstName))
        {
            throw new ValidationException("firstName", "El nombre no es válido: no se permiten caracteres especiales.");
        }

        if (!NameRules.IsValid(command.LastName))
        {
            throw new ValidationException("lastName", "El apellido no es válido: no se permiten caracteres especiales.");
        }

        if (!string.IsNullOrWhiteSpace(command.SecondName) && !NameRules.IsValid(command.SecondName))
        {
            throw new ValidationException("secondName", "El segundo nombre no es válido: no se permiten caracteres especiales.");
        }
    }

    private async Task<Role> ResolveRoleAsync(RoleName? roleName)
    {
        if (roleName is null)
        {
            throw new ValidationException("role", "El rol es obligatorio.");
        }

        var role = await _roles.GetByNameAsync(roleName.Value);
        if (role is null)
        {
            throw new ValidationException("role", "El rol indicado no existe.");
        }

        return role;
    }

    private static void ValidatePasswordConfirmation(CreateUserCommand command)
    {
        if (!string.Equals(command.Password, command.PasswordConfirmation, StringComparison.Ordinal))
        {
            throw new ValidationException("passwordConfirmation", "Las contraseñas no coinciden.");
        }
    }

    private static void ValidatePasswordPolicy(string password)
    {
        if (!PasswordPolicy.HasMinLength(password))
        {
            throw new ValidationException("password", $"La contraseña debe tener al menos {PasswordPolicy.MinLength} caracteres.");
        }

        if (PasswordPolicy.Evaluate(password) < PasswordStrength.Secure)
        {
            throw new ValidationException("password", "La contraseña debe tener fortaleza \"Seguro\" o superior.");
        }
    }

    private static string ValidateAndNormalizeEmail(string rawEmail)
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

    private static string? NormalizeSecondName(string? secondName) =>
        string.IsNullOrWhiteSpace(secondName) ? null : secondName.Trim();
}
