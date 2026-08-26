using LibraryManagement.Domain.Entities;

namespace LibraryManagement.Domain.Interfaces.Repositories;

/// <summary>Repositorio de reservas.</summary>
public interface IReservationRepository : IRepository<Reservation>
{
    Task<Reservation?> GetWithDetailsAsync(int id, CancellationToken cancellationToken = default);

    Task<bool> HasActiveReservationAsync(int userId, int bookId, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<Reservation>> GetByUserAsync(int userId, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<Reservation>> GetAllWithDetailsAsync(CancellationToken cancellationToken = default);

    /// <summary>Reserva activa más antigua de un libro (prioridad de cola).</summary>
    Task<Reservation?> GetOldestActiveForBookAsync(int bookId, CancellationToken cancellationToken = default);
}
