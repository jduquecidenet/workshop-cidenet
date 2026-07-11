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
        UserFieldValidation.ValidateNames(command.FirstName, command.SecondName, command.LastName);

        var role = await ResolveRoleAsync(command.Role);
        ValidatePasswordConfirmation(command);
        ValidatePasswordPolicy(command.Password);

        var email = UserFieldValidation.ValidateAndNormalizeEmail(command.Email);

        var existing = await _users.FindByEmailAsync(email);
        var passwordHash = _hasher.Hash(command.Password);

        if (existing is not null)
        {
            if (existing.Status != UserStatus.Deleted)
            {
                throw new ValidationException("email", "Ya existe un usuario con este email.");
            }

            existing.Reactivate(command.FirstName.Trim(), UserFieldValidation.NormalizeSecondName(command.SecondName), command.LastName.Trim(), passwordHash, role);
            await _users.SaveChangesAsync();
            return UserDto.From(existing);
        }

        var user = User.Create(
            email,
            passwordHash,
            role,
            command.FirstName.Trim(),
            UserFieldValidation.NormalizeSecondName(command.SecondName),
            command.LastName.Trim());

        await _users.AddAsync(user);
        await _users.SaveChangesAsync();
        return UserDto.From(user);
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

}
