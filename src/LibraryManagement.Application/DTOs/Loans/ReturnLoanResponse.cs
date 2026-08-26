using LibraryManagement.Application.DTOs.Fines;

namespace LibraryManagement.Application.DTOs.Loans;

/// <summary>
/// Resultado de una devolución. Incluye la multa generada cuando la
/// devolución fue tardía.
/// </summary>
public record ReturnLoanResponse(LoanDto Loan, FineDto? Fine);
