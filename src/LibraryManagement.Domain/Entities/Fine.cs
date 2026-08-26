using LibraryManagement.Domain.Enums;

namespace LibraryManagement.Domain.Entities;

/// <summary>
/// Multa generada por la devolución tardía de un préstamo.
/// </summary>
public class Fine : BaseEntity
{
    public int LoanId { get; set; }

    public Loan Loan { get; set; } = null!;

    public int UserId { get; set; }

    public User User { get; set; } = null!;

    /// <summary>Valor de la multa (tarifa diaria x días de retraso).</summary>
    public decimal Amount { get; set; }

    /// <summary>Días de retraso con los que se calculó la multa.</summary>
    public int OverdueDays { get; set; }

    public FineStatus Status { get; set; } = FineStatus.Pending;

    public DateTime? PaidAt { get; set; }
}
