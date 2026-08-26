using System.ComponentModel.DataAnnotations;
using LibraryManagement.Domain.Enums;

namespace LibraryManagement.Application.DTOs.Users;

/// <summary>Datos para que un administrador cree un usuario.</summary>
public class CreateUserRequest
{
    [Required, MaxLength(150)]
    public string FullName { get; set; } = null!;

    [Required, EmailAddress, MaxLength(150)]
    public string Email { get; set; } = null!;

    [Required, MinLength(8), MaxLength(100)]
    public string Password { get; set; } = null!;

    /// <summary>Perfil del usuario: Admin o Reader.</summary>
    public UserRole Role { get; set; } = UserRole.Reader;
}
