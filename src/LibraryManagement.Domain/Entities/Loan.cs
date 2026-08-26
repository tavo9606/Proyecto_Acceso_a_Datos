using LibraryManagement.Domain.Enums;

namespace LibraryManagement.Domain.Entities;

/// <summary>
/// Préstamo de un ejemplar de un libro a un usuario.
/// </summary>
public class Loan : BaseEntity
{
    public int BookId { get; set; }

    public Book Book { get; set; } = null!;

    public int UserId { get; set; }

    public User User { get; set; } = null!;

    /// <summary>Fecha en que se registró el préstamo.</summary>
    public DateTime LoanDate { get; set; }

    /// <summary>Fecha límite para devolver el libro.</summary>
    public DateTime DueDate { get; set; }

    /// <summary>Fecha real de devolución; nula mientras el préstamo esté activo.</summary>
    public DateTime? ReturnDate { get; set; }

    public LoanStatus Status { get; set; } = LoanStatus.Active;

    /// <summary>Multa generada si la devolución fue tardía.</summary>
    public Fine? Fine { get; set; }
}
