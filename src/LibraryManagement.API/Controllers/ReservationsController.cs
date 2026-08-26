using LibraryManagement.API.Extensions;
using LibraryManagement.Application.DTOs.Reservations;
using LibraryManagement.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace LibraryManagement.API.Controllers;

/// <summary>Reservas de libros sin ejemplares disponibles.</summary>
[ApiController]
[Route("api/reservations")]
[Authorize]
public class ReservationsController : ControllerBase
{
    private readonly IReservationService _reservationService;

    public ReservationsController(IReservationService reservationService)
    {
        _reservationService = reservationService;
    }

    /// <summary>Crea una reserva para el usuario autenticado.</summary>
    [HttpPost]
    [ProducesResponseType(typeof(ReservationDto), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<ReservationDto>> Create(CreateReservationRequest request, CancellationToken cancellationToken)
    {
        var reservation = await _reservationService.CreateAsync(request, User.GetUserId(), cancellationToken);
        return StatusCode(StatusCodes.Status201Created, reservation);
    }

    /// <summary>Cancela una reserva propia (o cualquiera, si es administrador).</summary>
    [HttpPost("{id:int}/cancel")]
    [ProducesResponseType(typeof(ReservationDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ReservationDto>> Cancel(int id, CancellationToken cancellationToken)
        => Ok(await _reservationService.CancelAsync(id, User.GetUserId(), User.IsAdmin(), cancellationToken));

    /// <summary>
    /// Lista reservas. Un administrador ve todas; un lector solo las suyas.
    /// </summary>
    [HttpGet]
    [ProducesResponseType(typeof(IReadOnlyList<ReservationDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<ReservationDto>>> GetAll(CancellationToken cancellationToken)
    {
        var reservations = User.IsAdmin()
            ? await _reservationService.GetAllAsync(cancellationToken)
            : await _reservationService.GetByUserAsync(User.GetUserId(), cancellationToken);

        return Ok(reservations);
    }
}
