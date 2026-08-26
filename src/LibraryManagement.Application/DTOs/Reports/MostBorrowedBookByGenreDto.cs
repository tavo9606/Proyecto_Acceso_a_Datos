namespace LibraryManagement.Application.DTOs.Reports;

/// <summary>Libro más prestado dentro de un género o categoría.</summary>
public record MostBorrowedBookByGenreDto(
    string Genre,
    int BookId,
    string Title,
    string Author,
    int LoanCount);
