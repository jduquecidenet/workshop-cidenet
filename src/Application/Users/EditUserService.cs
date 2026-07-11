using Application.Abstractions;
using Application.Common;

namespace Application.Users;

/// <summary>
/// Edita los datos de un usuario (US-003): nombres y email. No cambia el rol (inmutable),
/// ni la contraseña, ni el estado. Valida formato/dominio de email y unicidad excluyendo
/// el propio registro.
/// </summary>
public class EditUserService
{
    private readonly IUserRepository _users;

    public EditUserService(IUserRepository users)
    {
        _users = users;
    }

    public async Task<UserDto> EditAsync(Guid id, EditUserCommand command)
    {
        var user = await _users.FindByIdAsync(id)
            ?? throw new NotFoundException("El usuario no existe.");

        UserFieldValidation.ValidateNames(command.FirstName, command.SecondName, command.LastName);
        var email = UserFieldValidation.ValidateAndNormalizeEmail(command.Email);

        var existing = await _users.FindByEmailAsync(email);
        if (existing is not null && existing.Id != id)
        {
            throw new ValidationException("email", "Ya existe un usuario con este email.");
        }

        user.UpdateProfile(
            command.FirstName.Trim(),
            UserFieldValidation.NormalizeSecondName(command.SecondName),
            command.LastName.Trim(),
            email);

        await _users.SaveChangesAsync();
        return UserDto.From(user);
    }
}
