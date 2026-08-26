namespace LibraryManagement.Application.DTOs.Books;

/// <summary>Representación de un libro que expone la API.</summary>
public record BookDto(
    int Id,
    string Title,
    string Author,
    string Isbn,
    string Genre,
    int PublicationYear,
    string? Description,
    int TotalCopies,
    int AvailableCopies);
