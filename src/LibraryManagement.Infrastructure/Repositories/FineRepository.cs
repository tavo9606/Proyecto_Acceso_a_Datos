using LibraryManagement.Domain.Entities;
using LibraryManagement.Domain.Enums;
using LibraryManagement.Domain.Interfaces.Repositories;
using LibraryManagement.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace LibraryManagement.Infrastructure.Repositories;

public class FineRepository : Repository<Fine>, IFineRepository
{
    public FineRepository(LibraryDbContext context) : base(context)
    {
    }

    public async Task<Fine?> GetWithDetailsAsync(int id, CancellationToken cancellationToken = default)
        => await DbSet
            .Include(f => f.User)
            .Include(f => f.Loan).ThenInclude(l => l.Book)
            .FirstOrDefaultAsync(f => f.Id == id, cancellationToken);

    public async Task<IReadOnlyList<Fine>> GetByUserAsync(int userId, CancellationToken cancellationToken = default)
        => await DbSet.AsNoTracking()
            .Include(f => f.User)
            .Include(f => f.Loan).ThenInclude(l => l.Book)
            .Where(f => f.UserId == userId)
            .OrderByDescending(f => f.CreatedAt)
            .ToListAsync(cancellationToken);

    public async Task<IReadOnlyList<Fine>> GetAllWithDetailsAsync(CancellationToken cancellationToken = default)
        => await DbSet.AsNoTracking()
            .Include(f => f.User)
            .Include(f => f.Loan).ThenInclude(l => l.Book)
            .OrderByDescending(f => f.CreatedAt)
            .ToListAsync(cancellationToken);

    public async Task<bool> HasPendingFinesAsync(int userId, CancellationToken cancellationToken = default)
        => await DbSet.AnyAsync(f => f.UserId == userId && f.Status == FineStatus.Pending, cancellationToken);
}
