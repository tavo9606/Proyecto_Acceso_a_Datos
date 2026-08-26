using LibraryManagement.Application.DTOs.Reports;
using LibraryManagement.Application.Interfaces;
using LibraryManagement.Domain.Interfaces;

namespace LibraryManagement.Application.Services;

/// <summary>Reportes de la biblioteca.</summary>
public class ReportService : IReportService
{
    private readonly IUnitOfWork _unitOfWork;

    public ReportService(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<IReadOnlyList<MostBorrowedBookByGenreDto>> GetMostBorrowedByGenreAsync(CancellationToken cancellationToken = default)
    {
        var rows = await _unitOfWork.Loans.GetMostBorrowedByGenreAsync(cancellationToken);

        return rows
            .Select(r => new MostBorrowedBookByGenreDto(r.Genre, r.Book.Id, r.Book.Title, r.Book.Author, r.LoanCount))
            .OrderBy(r => r.Genre)
            .ToList();
    }
}
