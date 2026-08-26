using LibraryManagement.Domain.Entities;
using LibraryManagement.Domain.Enums;
using LibraryManagement.Domain.Interfaces.Repositories;
using LibraryManagement.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace LibraryManagement.Infrastructure.Repositories;

public class ReservationRepository : Repository<Reservation>, IReservationRepository
{
    public ReservationRepository(LibraryDbContext context) : base(context)
    {
    }

    public async Task<Reservation?> GetWithDetailsAsync(int id, CancellationToken cancellationToken = default)
        => await DbSet
            .Include(r => r.Book)
            .Include(r => r.User)
            .FirstOrDefaultAsync(r => r.Id == id, cancellationToken);

    public async Task<bool> HasActiveReservationAsync(int userId, int bookId, CancellationToken cancellationToken = default)
        => await DbSet.AnyAsync(
            r => r.UserId == userId && r.BookId == bookId && r.Status == ReservationStatus.Active,
            cancellationToken);

    public async Task<IReadOnlyList<Reservation>> GetByUserAsync(int userId, CancellationToken cancellationToken = default)
        => await DbSet.AsNoTracking()
            .Include(r => r.Book)
            .Include(r => r.User)
            .Where(r => r.UserId == userId)
            .OrderByDescending(r => r.ReservationDate)
            .ToListAsync(cancellationToken);

    public async Task<IReadOnlyList<Reservation>> GetAllWithDetailsAsync(CancellationToken cancellationToken = default)
        => await DbSet.AsNoTracking()
            .Include(r => r.Book)
            .Include(r => r.User)
            .OrderByDescending(r => r.ReservationDate)
            .ToListAsync(cancellationToken);

    public async Task<Reservation?> GetOldestActiveForBookAsync(int bookId, CancellationToken cancellationToken = default)
        => await DbSet
            .Where(r => r.BookId == bookId && r.Status == ReservationStatus.Active && r.ExpirationDate > DateTime.UtcNow)
            .OrderBy(r => r.ReservationDate)
            .FirstOrDefaultAsync(cancellationToken);
}
