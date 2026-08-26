namespace LibraryManagement.Application.Interfaces;

/// <summary>Abstracción del hasheo de contraseñas (implementada en Infrastructure).</summary>
public interface IPasswordHasher
{
    string Hash(string password);

    bool Verify(string password, string passwordHash);
}
