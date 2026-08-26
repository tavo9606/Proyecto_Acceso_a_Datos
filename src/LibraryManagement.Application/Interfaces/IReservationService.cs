using LibraryManagement.Application.DTOs.Reservations;

namespace LibraryManagement.Application.Interfaces;

/// <summary>Casos de uso de reservas.</summary>
public interface IReservationService
{
    Task<ReservationDto> CreateAsync(CreateReservationRequest request, int userId, CancellationToken cancellationToken = default);

    Task<ReservationDto> CancelAsync(int reservationId, int requestingUserId, bool isAdmin, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<ReservationDto>> GetAllAsync(CancellationToken cancellationToken = default);

    Task<IReadOnlyList<ReservationDto>> GetByUserAsync(int userId, CancellationToken cancellationToken = default);
}
