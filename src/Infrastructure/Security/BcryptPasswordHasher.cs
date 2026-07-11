using Application.Abstractions;

namespace Infrastructure.Security;

/// <summary>
/// Implementación de <see cref="IPasswordHasher"/> con BCrypt. La contraseña se guarda
/// siempre hasheada, nunca en texto plano (US-009-SEC).
/// </summary>
public class BcryptPasswordHasher : IPasswordHasher
{
    public string Hash(string password) => BCrypt.Net.BCrypt.HashPassword(password);

    public bool Verify(string password, string hash) => BCrypt.Net.BCrypt.Verify(password, hash);
}
