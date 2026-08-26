using LibraryManagement.API.Extensions;
using LibraryManagement.Application.DTOs.Loans;
using LibraryManagement.Application.Interfaces;
using LibraryManagement.Domain.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace LibraryManagement.API.Controllers;

/// <summary>Préstamos y devoluciones de libros.</summary>
[ApiController]
[Route("api/loans")]
[Authorize]
public class LoansController : ControllerBase
{
    private readonly ILoanService _loanService;

    public LoansController(ILoanService loanService)
    {
        _loanService = loanService;
    }

    /// <summary>
    /// Registra un préstamo. Un lector se presta a sí mismo; un administrador
    /// puede prestar a nombre de cualquier usuario enviando userId.
    /// </summary>
    [HttpPost]
    [ProducesResponseType(typeof(LoanDto), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<LoanDto>> Create(CreateLoanRequest request, CancellationToken cancellationToken)
    {
        var loan = await _loanService.CreateAsync(request, User.GetUserId(), User.IsAdmin(), cancellationToken);
        return CreatedAtAction(nameof(GetById), new { id = loan.Id }, loan);
    }

    /// <summary>
    /// Registra la devolución de un préstamo. Si hay retraso, genera la multa
    /// correspondiente y la incluye en la respuesta.
    /// </summary>
    [HttpPost("{id:int}/return")]
    [ProducesResponseType(typeof(ReturnLoanResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ReturnLoanResponse>> Return(int id, CancellationToken cancellationToken)
        => Ok(await _loanService.ReturnAsync(id, User.GetUserId(), User.IsAdmin(), cancellationToken));

    /// <summary>Consulta un préstamo propio (o cualquiera, si es administrador).</summary>
    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(LoanDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<LoanDto>> GetById(int id, CancellationToken cancellationToken)
        => Ok(await _loanService.GetByIdAsync(id, User.GetUserId(), User.IsAdmin(), cancellationToken));

    /// <summary>
    /// Lista préstamos. Un administrador ve todos (filtrables por estado);
    /// un lector solo los suyos.
    /// </summary>
    [HttpGet]
    [ProducesResponseType(typeof(IReadOnlyList<LoanDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<LoanDto>>> GetAll([FromQuery] LoanStatus? status, CancellationToken cancellationToken)
    {
        var loans = User.IsAdmin()
            ? await _loanService.GetAllAsync(status, cancellationToken)
            : await _loanService.GetByUserAsync(User.GetUserId(), cancellationToken);

        return Ok(loans);
    }
}
