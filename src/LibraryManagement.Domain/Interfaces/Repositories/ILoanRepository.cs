using LibraryManagement.Domain.Entities;
using LibraryManagement.Domain.Enums;

namespace LibraryManagement.Domain.Interfaces.Repositories;

/// <summary>Repositorio de préstamos.</summary>
public interface ILoanRepository : IRepository<Loan>
{
    Task<Loan?> GetWithDetailsAsync(int id, CancellationToken cancellationToken = default);

    Task<int> CountActiveByUserAsync(int userId, CancellationToken cancellationToken = default);

    Task<bool> HasActiveLoanForBookAsync(int userId, int bookId, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<Loan>> GetByUserAsync(int userId, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<Loan>> GetByStatusAsync(LoanStatus? status, CancellationToken cancellationToken = default);

    /// <summary>
    /// Devuelve, por cada género, el libro con más préstamos registrados.
    /// </summary>
    Task<IReadOnlyList<(string Genre, Book Book, int LoanCount)>> GetMostBorrowedByGenreAsync(CancellationToken cancellationToken = default);
}
