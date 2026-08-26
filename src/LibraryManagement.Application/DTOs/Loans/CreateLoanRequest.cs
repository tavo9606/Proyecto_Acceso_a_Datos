using System.ComponentModel.DataAnnotations;

namespace LibraryManagement.Application.DTOs.Loans;

/// <summary>Datos para registrar un préstamo.</summary>
public class CreateLoanRequest
{
    [Range(1, int.MaxValue)]
    public int BookId { get; set; }

    /// <summary>
    /// Usuario destinatario del préstamo. Solo los administradores pueden
    /// prestar a nombre de otro usuario; un lector siempre se presta a sí mismo.
    /// </summary>
    public int? UserId { get; set; }
}
