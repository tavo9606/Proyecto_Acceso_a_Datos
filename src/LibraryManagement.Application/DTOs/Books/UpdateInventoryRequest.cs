using System.ComponentModel.DataAnnotations;

namespace LibraryManagement.Application.DTOs.Books;

/// <summary>Ajuste del inventario de un libro.</summary>
public class UpdateInventoryRequest
{
    /// <summary>Nuevo número total de ejemplares del libro.</summary>
    [Range(0, 10000)]
    public int TotalCopies { get; set; }
}
