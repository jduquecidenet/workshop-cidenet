namespace Domain.Users;

/// <summary>
/// Estado de una cuenta de usuario. El borrado es lógico (Deleted), nunca físico (US-011-AUD).
/// </summary>
public enum UserStatus
{
    Active,
    Inactive,
    Deleted,
}
