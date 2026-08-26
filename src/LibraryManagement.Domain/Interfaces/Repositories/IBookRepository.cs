using LibraryManagement.Domain.Entities;

namespace LibraryManagement.Domain.Interfaces.Repositories;

/// <summary>Repositorio de libros con búsquedas específicas del catálogo.</summary>
public interface IBookRepository : IRepository<Book>
{
    Task<Book?> GetByIsbnAsync(string isbn, CancellationToken cancellationToken = default);

    /// <summary>
    /// Búsqueda paginada por distintos criterios; los parámetros nulos se ignoran.
    /// </summary>
    Task<(IReadOnlyList<Book> Items, int TotalCount)> SearchAsync(
        string? title,
        string? author,
        string? genre,
        string? isbn,
        bool? availableOnly,
        int page,
        int pageSize,
        CancellationToken cancellationToken = default);
}
