using System.ComponentModel.DataAnnotations;

namespace LibraryManagement.Application.DTOs.Books;

/// <summary>Datos para registrar un libro nuevo.</summary>
public class CreateBookRequest
{
    [Required, MaxLength(200)]
    public string Title { get; set; } = null!;

    [Required, MaxLength(150)]
    public string Author { get; set; } = null!;

    [Required, MaxLength(20)]
    public string Isbn { get; set; } = null!;

    [Required, MaxLength(80)]
    public string Genre { get; set; } = null!;

    [Range(1, 2100)]
    public int PublicationYear { get; set; }

    [MaxLength(2000)]
    public string? Description { get; set; }

    /// <summary>Ejemplares iniciales en inventario.</summary>
    [Range(1, 10000)]
    public int TotalCopies { get; set; } = 1;
}
