using LibraryManagement.Domain.Entities;
using LibraryManagement.Domain.Enums;
using LibraryManagement.Domain.Interfaces.Repositories;
using LibraryManagement.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace LibraryManagement.Infrastructure.Repositories;

public class LoanRepository : Repository<Loan>, ILoanRepository
{
    public LoanRepository(LibraryDbContext context) : base(context)
    {
    }

    public async Task<Loan?> GetWithDetailsAsync(int id, CancellationToken cancellationToken = default)
        => await DbSet
            .Include(l => l.Book)
            .Include(l => l.User)
            .FirstOrDefaultAsync(l => l.Id == id, cancellationToken);

    public async Task<int> CountActiveByUserAsync(int userId, CancellationToken cancellationToken = default)
        => await DbSet.CountAsync(l => l.UserId == userId && l.Status == LoanStatus.Active, cancellationToken);

    public async Task<bool> HasActiveLoanForBookAsync(int userId, int bookId, CancellationToken cancellationToken = default)
        => await DbSet.AnyAsync(
            l => l.UserId == userId && l.BookId == bookId && l.Status == LoanStatus.Active,
            cancellationToken);

    public async Task<IReadOnlyList<Loan>> GetByUserAsync(int userId, CancellationToken cancellationToken = default)
        => await DbSet.AsNoTracking()
            .Include(l => l.Book)
            .Include(l => l.User)
            .Where(l => l.UserId == userId)
            .OrderByDescending(l => l.LoanDate)
            .ToListAsync(cancellationToken);

    public async Task<IReadOnlyList<Loan>> GetByStatusAsync(LoanStatus? status, CancellationToken cancellationToken = default)
    {
        var query = DbSet.AsNoTracking()
            .Include(l => l.Book)
            .Include(l => l.User)
            .AsQueryable();

        if (status.HasValue)
        {
            query = query.Where(l => l.Status == status.Value);
        }

        return await query.OrderByDescending(l => l.LoanDate).ToListAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<(string Genre, Book Book, int LoanCount)>> GetMostBorrowedByGenreAsync(CancellationToken cancellationToken = default)
    {
        // Conteo de préstamos por libro, traducido a SQL (GROUP BY).
        var counts = await DbSet
            .GroupBy(l => l.BookId)
            .Select(g => new { BookId = g.Key, LoanCount = g.Count() })
            .ToListAsync(cancellationToken);

        if (counts.Count == 0)
        {
            return Array.Empty<(string, Book, int)>();
        }

        var bookIds = counts.Select(c => c.BookId).ToList();
        var books = await Context.Books.AsNoTracking()
            .Where(b => bookIds.Contains(b.Id))
            .ToDictionaryAsync(b => b.Id, cancellationToken);

        // Por cada género se elige el libro con más préstamos.
        return counts
            .Where(c => books.ContainsKey(c.BookId))
            .Select(c => (Book: books[c.BookId], c.LoanCount))
            .GroupBy(x => x.Book.Genre)
            .Select(g =>
            {
                var top = g.OrderByDescending(x => x.LoanCount).ThenBy(x => x.Book.Title).First();
                return (Genre: g.Key, top.Book, top.LoanCount);
            })
            .ToList();
    }
}
