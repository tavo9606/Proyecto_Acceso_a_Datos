using LibraryManagement.Application.DTOs.Reports;
using LibraryManagement.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace LibraryManagement.API.Controllers;

/// <summary>Reportes y estadísticas de la biblioteca.</summary>
[ApiController]
[Route("api/reports")]
[Authorize]
public class ReportsController : ControllerBase
{
    private readonly IReportService _reportService;

    public ReportsController(IReportService reportService)
    {
        _reportService = reportService;
    }

    /// <summary>Libro más prestado por cada género o categoría.</summary>
    [HttpGet("most-borrowed-by-genre")]
    [ProducesResponseType(typeof(IReadOnlyList<MostBorrowedBookByGenreDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<MostBorrowedBookByGenreDto>>> GetMostBorrowedByGenre(CancellationToken cancellationToken)
        => Ok(await _reportService.GetMostBorrowedByGenreAsync(cancellationToken));
}
