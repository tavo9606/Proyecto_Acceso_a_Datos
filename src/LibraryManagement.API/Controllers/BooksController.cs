using LibraryManagement.Application.Common;
using LibraryManagement.Application.DTOs.Books;
using LibraryManagement.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace LibraryManagement.API.Controllers;

/// <summary>Gestión del catálogo de libros y su inventario.</summary>
[ApiController]
[Route("api/books")]
public class BooksController : ControllerBase
{
    private readonly IBookService _bookService;

    public BooksController(IBookService bookService)
    {
        _bookService = bookService;
    }

    /// <summary>
    /// Búsqueda paginada del catálogo por título, autor, género, ISBN o
    /// disponibilidad. Es pública: no requiere autenticación.
    /// </summary>
    [HttpGet]
    [AllowAnonymous]
    [ProducesResponseType(typeof(PagedResult<BookDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<PagedResult<BookDto>>> Search([FromQuery] BookSearchParams searchParams, CancellationToken cancellationToken)
        => Ok(await _bookService.SearchAsync(searchParams, cancellationToken));

    /// <summary>Consulta un libro por su identificador.</summary>
    [HttpGet("{id:int}")]
    [AllowAnonymous]
    [ProducesResponseType(typeof(BookDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<BookDto>> GetById(int id, CancellationToken cancellationToken)
        => Ok(await _bookService.GetByIdAsync(id, cancellationToken));

    /// <summary>Registra un libro nuevo (solo administradores).</summary>
    [HttpPost]
    [Authorize(Roles = "Admin")]
    [ProducesResponseType(typeof(BookDto), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
    public async Task<ActionResult<BookDto>> Create(CreateBookRequest request, CancellationToken cancellationToken)
    {
        var book = await _bookService.CreateAsync(request, cancellationToken);
        return CreatedAtAction(nameof(GetById), new { id = book.Id }, book);
    }

    /// <summary>Actualiza los datos de un libro (solo administradores).</summary>
    [HttpPut("{id:int}")]
    [Authorize(Roles = "Admin")]
    [ProducesResponseType(typeof(BookDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<BookDto>> Update(int id, UpdateBookRequest request, CancellationToken cancellationToken)
        => Ok(await _bookService.UpdateAsync(id, request, cancellationToken));

    /// <summary>Elimina un libro sin préstamos activos (solo administradores).</summary>
    [HttpDelete("{id:int}")]
    [Authorize(Roles = "Admin")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
    {
        await _bookService.DeleteAsync(id, cancellationToken);
        return NoContent();
    }

    /// <summary>Ajusta el inventario total de un libro (solo administradores).</summary>
    [HttpPatch("{id:int}/inventory")]
    [Authorize(Roles = "Admin")]
    [ProducesResponseType(typeof(BookDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<BookDto>> UpdateInventory(int id, UpdateInventoryRequest request, CancellationToken cancellationToken)
        => Ok(await _bookService.UpdateInventoryAsync(id, request, cancellationToken));
}
