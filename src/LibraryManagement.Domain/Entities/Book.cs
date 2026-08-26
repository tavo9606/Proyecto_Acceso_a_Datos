namespace LibraryManagement.Domain.Entities;

/// <summary>
/// Libro del catálogo. El inventario se controla con
/// <see cref="TotalCopies"/> (ejemplares totales) y
/// <see cref="AvailableCopies"/> (ejemplares disponibles para préstamo).
/// </summary>
public class Book : BaseEntity
{
    public string Title { get; set; } = null!;

    public string Author { get; set; } = null!;

    /// <summary>ISBN único del libro.</summary>
    public string Isbn { get; set; } = null!;

    /// <summary>Género o categoría (novela, ciencia, historia, etc.).</summary>
    public string Genre { get; set; } = null!;

    public int PublicationYear { get; set; }

    public string? Description { get; set; }

    /// <summary>Número total de ejemplares que posee la biblioteca.</summary>
    public int TotalCopies { get; set; }

    /// <summary>Ejemplares disponibles en este momento para prestar.</summary>
    public int AvailableCopies { get; set; }

    public ICollection<Loan> Loans { get; set; } = new List<Loan>();

    public ICollection<Reservation> Reservations { get; set; } = new List<Reservation>();
}
