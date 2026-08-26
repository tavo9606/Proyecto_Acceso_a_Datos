using LibraryManagement.Application.DTOs.Reports;

namespace LibraryManagement.Application.Interfaces;

/// <summary>Reportes y estadísticas de la biblioteca.</summary>
public interface IReportService
{
    Task<IReadOnlyList<MostBorrowedBookByGenreDto>> GetMostBorrowedByGenreAsync(CancellationToken cancellationToken = default);
}
