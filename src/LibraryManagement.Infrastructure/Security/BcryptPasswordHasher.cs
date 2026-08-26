using LibraryManagement.Application.Interfaces;

namespace LibraryManagement.Infrastructure.Security;

/// <summary>Hasheo de contraseñas con BCrypt (sal incluida en el hash).</summary>
public class BcryptPasswordHasher : IPasswordHasher
{
    public string Hash(string password) => BCrypt.Net.BCrypt.HashPassword(password);

    public bool Verify(string password, string passwordHash) => BCrypt.Net.BCrypt.Verify(password, passwordHash);
}
