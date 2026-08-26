using LibraryManagement.Domain.Enums;

namespace LibraryManagement.Domain.Entities;

/// <summary>
/// Reserva de un libro sin ejemplares disponibles. Cuando el libro vuelve a
/// estar disponible, el usuario con la reserva más antigua tiene prioridad.
/// </summary>
public class Reservation : BaseEntity
{
    public int BookId { get; set; }

    public Book Book { get; set; } = null!;

    public int UserId { get; set; }

    public User User { get; set; } = null!;

    public DateTime ReservationDate { get; set; }

    /// <summary>Fecha en que la reserva vence si no se utiliza.</summary>
    public DateTime ExpirationDate { get; set; }

    public ReservationStatus Status { get; set; } = ReservationStatus.Active;
}
