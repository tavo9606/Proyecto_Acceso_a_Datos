using System.ComponentModel.DataAnnotations;

namespace LibraryManagement.Application.DTOs.Auth;

/// <summary>Credenciales de inicio de sesión.</summary>
public class LoginRequest
{
    [Required, EmailAddress]
    public string Email { get; set; } = null!;

    [Required]
    public string Password { get; set; } = null!;
}
