using LibraryManagement.Application.DTOs.Users;

namespace LibraryManagement.Application.DTOs.Auth;

/// <summary>Respuesta de autenticación con el token JWT emitido.</summary>
public record AuthResponse(string Token, DateTime ExpiresAt, UserDto User);
