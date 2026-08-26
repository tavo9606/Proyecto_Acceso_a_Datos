using System.ComponentModel.DataAnnotations;
using LibraryManagement.Domain.Enums;

namespace LibraryManagement.Application.DTOs.Users;

/// <summary>Datos para actualizar un usuario.</summary>
public class UpdateUserRequest
{
    [Required, MaxLength(150)]
    public string FullName { get; set; } = null!;

    [Required, EmailAddress, MaxLength(150)]
    public string Email { get; set; } = null!;

    public UserRole Role { get; set; }

    public bool IsActive { get; set; } = true;
}
