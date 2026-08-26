using LibraryManagement.API.Extensions;
using LibraryManagement.Application.DTOs.Fines;
using LibraryManagement.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace LibraryManagement.API.Controllers;

/// <summary>Multas por retraso en devoluciones.</summary>
[ApiController]
[Route("api/fines")]
[Authorize]
public class FinesController : ControllerBase
{
    private readonly IFineService _fineService;

    public FinesController(IFineService fineService)
    {
        _fineService = fineService;
    }

    /// <summary>
    /// Lista multas. Un administrador ve todas; un lector solo las suyas.
    /// </summary>
    [HttpGet]
    [ProducesResponseType(typeof(IReadOnlyList<FineDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<FineDto>>> GetAll(CancellationToken cancellationToken)
    {
        var fines = User.IsAdmin()
            ? await _fineService.GetAllAsync(cancellationToken)
            : await _fineService.GetByUserAsync(User.GetUserId(), cancellationToken);

        return Ok(fines);
    }

    /// <summary>Registra el pago de una multa.</summary>
    [HttpPost("{id:int}/pay")]
    [ProducesResponseType(typeof(FineDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<FineDto>> Pay(int id, CancellationToken cancellationToken)
        => Ok(await _fineService.PayAsync(id, User.GetUserId(), User.IsAdmin(), cancellationToken));
}
