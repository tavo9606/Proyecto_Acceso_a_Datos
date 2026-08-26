using System.ComponentModel.DataAnnotations;

namespace LibraryManagement.Application.DTOs.Auth;

/// <summary>Autorregistro de un lector.</summary>
public class RegisterRequest
{
    [Required, MaxLength(150)]
    public string FullName { get; set; } = null!;

    [Required, EmailAddress, MaxLength(150)]
    public string Email { get; set; } = null!;

    [Required, MinLength(8), MaxLength(100)]
    public string Password { get; set; } = null!;
}
