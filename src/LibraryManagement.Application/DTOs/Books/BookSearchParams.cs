namespace LibraryManagement.Application.DTOs.Books;

/// <summary>Criterios de búsqueda del catálogo; todos son opcionales.</summary>
public class BookSearchParams
{
    public string? Title { get; set; }

    public string? Author { get; set; }

    public string? Genre { get; set; }

    public string? Isbn { get; set; }

    /// <summary>Si es true, solo libros con ejemplares disponibles.</summary>
    public bool? AvailableOnly { get; set; }

    public int Page { get; set; } = 1;

    public int PageSize { get; set; } = 10;
}
