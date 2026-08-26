namespace LibraryManagement.Application.DTOs.Users;

/// <summary>Representación de un usuario que expone la API (sin credenciales).</summary>
public record UserDto(
    int Id,
    string FullName,
    string Email,
    string Role,
    bool IsActive,
    DateTime CreatedAt);
