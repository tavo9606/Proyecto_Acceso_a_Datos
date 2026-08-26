using LibraryManagement.Application.DTOs.Users;

namespace LibraryManagement.Application.Interfaces;

/// <summary>Casos de uso de administración de usuarios.</summary>
public interface IUserService
{
    Task<IReadOnlyList<UserDto>> GetAllAsync(CancellationToken cancellationToken = default);

    Task<UserDto> GetByIdAsync(int id, CancellationToken cancellationToken = default);

    Task<UserDto> CreateAsync(CreateUserRequest request, CancellationToken cancellationToken = default);

    Task<UserDto> UpdateAsync(int id, UpdateUserRequest request, CancellationToken cancellationToken = default);

    /// <summary>Desactiva el usuario (borrado lógico para conservar su historial).</summary>
    Task DeactivateAsync(int id, CancellationToken cancellationToken = default);
}
