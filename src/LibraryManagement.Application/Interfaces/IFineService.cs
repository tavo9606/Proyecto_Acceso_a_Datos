using LibraryManagement.Application.DTOs.Fines;

namespace LibraryManagement.Application.Interfaces;

/// <summary>Casos de uso de multas.</summary>
public interface IFineService
{
    Task<IReadOnlyList<FineDto>> GetAllAsync(CancellationToken cancellationToken = default);

    Task<IReadOnlyList<FineDto>> GetByUserAsync(int userId, CancellationToken cancellationToken = default);

    Task<FineDto> PayAsync(int fineId, int requestingUserId, bool isAdmin, CancellationToken cancellationToken = default);
}
