using LibraryManagement.Application.Common;
using LibraryManagement.Application.DTOs.Books;

namespace LibraryManagement.Application.Interfaces;

/// <summary>Casos de uso de gestión de libros.</summary>
public interface IBookService
{
    Task<PagedResult<BookDto>> SearchAsync(BookSearchParams searchParams, CancellationToken cancellationToken = default);

    Task<BookDto> GetByIdAsync(int id, CancellationToken cancellationToken = default);

    Task<BookDto> CreateAsync(CreateBookRequest request, CancellationToken cancellationToken = default);

    Task<BookDto> UpdateAsync(int id, UpdateBookRequest request, CancellationToken cancellationToken = default);

    Task DeleteAsync(int id, CancellationToken cancellationToken = default);

    Task<BookDto> UpdateInventoryAsync(int id, UpdateInventoryRequest request, CancellationToken cancellationToken = default);
}
