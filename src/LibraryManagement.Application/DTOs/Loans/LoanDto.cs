namespace LibraryManagement.Application.DTOs.Loans;

/// <summary>Representación de un préstamo.</summary>
public record LoanDto(
    int Id,
    int BookId,
    string BookTitle,
    int UserId,
    string UserFullName,
    DateTime LoanDate,
    DateTime DueDate,
    DateTime? ReturnDate,
    string Status);
