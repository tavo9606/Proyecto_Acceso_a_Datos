using LibraryManagement.Domain.Entities;
using LibraryManagement.Domain.Interfaces.Repositories;
using LibraryManagement.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace LibraryManagement.Infrastructure.Repositories;

public class BookRepository : Repository<Book>, IBookRepository
{
    public BookRepository(LibraryDbContext context) : base(context)
    {
    }

    public async Task<Book?> GetByIsbnAsync(string isbn, CancellationToken cancellationToken = default)
        => await DbSet.FirstOrDefaultAsync(b => b.Isbn == isbn, cancellationToken);

    public async Task<(IReadOnlyList<Book> Items, int TotalCount)> SearchAsync(
        string? title,
        string? author,
        string? genre,
        string? isbn,
        bool? availableOnly,
        int page,
        int pageSize,
        CancellationToken cancellationToken = default)
    {
        var query = DbSet.AsNoTracking().AsQueryable();

        if (!string.IsNullOrWhiteSpace(title))
        {
            query = query.Where(b => EF.Functions.ILike(b.Title, $"%{title.Trim()}%"));
        }

        if (!string.IsNullOrWhiteSpace(author))
        {
            query = query.Where(b => EF.Functions.ILike(b.Author, $"%{author.Trim()}%"));
        }

        if (!string.IsNullOrWhiteSpace(genre))
        {
            query = query.Where(b => EF.Functions.ILike(b.Genre, $"%{genre.Trim()}%"));
        }

        if (!string.IsNullOrWhiteSpace(isbn))
        {
            query = query.Where(b => b.Isbn == isbn.Trim());
        }

        if (availableOnly == true)
        {
            query = query.Where(b => b.AvailableCopies > 0);
        }

        var totalCount = await query.CountAsync(cancellationToken);

        var items = await query
            .OrderBy(b => b.Title)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(cancellationToken);

        return (items, totalCount);
    }
}
