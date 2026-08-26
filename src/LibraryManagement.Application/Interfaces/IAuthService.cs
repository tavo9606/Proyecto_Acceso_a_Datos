using LibraryManagement.Application.DTOs.Auth;

namespace LibraryManagement.Application.Interfaces;

/// <summary>Casos de uso de autenticación.</summary>
public interface IAuthService
{
    Task<AuthResponse> RegisterAsync(RegisterRequest request, CancellationToken cancellationToken = default);

    Task<AuthResponse> LoginAsync(LoginRequest request, CancellationToken cancellationToken = default);
}
