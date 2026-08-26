using LibraryManagement.Domain.Enums;

namespace LibraryManagement.Domain.Entities;

/// <summary>
/// Usuario del sistema. Puede ser administrador o lector según <see cref="Role"/>.
/// </summary>
public class User : BaseEntity
{
    public string FullName { get; set; } = null!;

    /// <summary>Correo electrónico único; se usa como credencial de acceso.</summary>
    public string Email { get; set; } = null!;

    /// <summary>Hash BCrypt de la contraseña. Nunca se almacena en texto plano.</summary>
    public string PasswordHash { get; set; } = null!;

    public UserRole Role { get; set; } = UserRole.Reader;

    /// <summary>Permite desactivar usuarios sin eliminar su historial.</summary>
    public bool IsActive { get; set; } = true;

    public ICollection<Loan> Loans { get; set; } = new List<Loan>();

    public ICollection<Reservation> Reservations { get; set; } = new List<Reservation>();

    public ICollection<Fine> Fines { get; set; } = new List<Fine>();
}
