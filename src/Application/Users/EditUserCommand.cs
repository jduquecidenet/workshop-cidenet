namespace Application.Users;

/// <summary>Datos editables de un usuario. No incluye rol, contraseña ni estado.</summary>
public class EditUserCommand
{
    public string FirstName { get; set; } = string.Empty;
    public string? SecondName { get; set; }
    public string LastName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
}
