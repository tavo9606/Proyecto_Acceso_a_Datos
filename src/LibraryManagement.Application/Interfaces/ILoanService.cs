using LibraryManagement.Application.DTOs.Loans;
using LibraryManagement.Domain.Enums;

namespace LibraryManagement.Application.Interfaces;

/// <summary>Casos de uso de préstamos y devoluciones.</summary>
public interface ILoanService
{
    /// <param name="requestingUserId">Usuario autenticado que hace la solicitud.</param>
    /// <param name="isAdmin">Indica si el solicitante es administrador.</param>
    Task<LoanDto> CreateAsync(CreateLoanRequest request, int requestingUserId, bool isAdmin, CancellationToken cancellationToken = default);

    Task<ReturnLoanResponse> ReturnAsync(int loanId, int requestingUserId, bool isAdmin, CancellationToken cancellationToken = default);

    Task<LoanDto> GetByIdAsync(int loanId, int requestingUserId, bool isAdmin, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<LoanDto>> GetAllAsync(LoanStatus? status, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<LoanDto>> GetByUserAsync(int userId, CancellationToken cancellationToken = default);
}
