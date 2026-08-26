namespace LibraryManagement.Application.DTOs.Fines;

/// <summary>Representación de una multa.</summary>
public record FineDto(
    int Id,
    int LoanId,
    int UserId,
    string UserFullName,
    string BookTitle,
    decimal Amount,
    int OverdueDays,
    string Status,
    DateTime CreatedAt,
    DateTime? PaidAt);
