using System.ComponentModel.DataAnnotations;

namespace LibraryManagement.Application.DTOs.Reservations;

/// <summary>Datos para crear una reserva.</summary>
public class CreateReservationRequest
{
    [Range(1, int.MaxValue)]
    public int BookId { get; set; }
}
