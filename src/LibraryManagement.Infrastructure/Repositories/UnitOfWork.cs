using LibraryManagement.Domain.Interfaces;
using LibraryManagement.Domain.Interfaces.Repositories;
using LibraryManagement.Infrastructure.Persistence;

namespace LibraryManagement.Infrastructure.Repositories;

/// <summary>
/// Unidad de trabajo sobre el DbContext: todos los repositorios comparten el
/// mismo contexto y los cambios se confirman juntos en SaveChangesAsync.
/// </summary>
public class UnitOfWork : IUnitOfWork
{
    private readonly LibraryDbContext _context;

    public UnitOfWork(
        LibraryDbContext context,
        IBookRepository books,
        IUserRepository users,
        ILoanRepository loans,
        IReservationRepository reservations,
        IFineRepository fines)
    {
        _context = context;
        Books = books;
        Users = users;
        Loans = loans;
        Reservations = reservations;
        Fines = fines;
    }

    public IBookRepository Books { get; }

    public IUserRepository Users { get; }

    public ILoanRepository Loans { get; }

    public IReservationRepository Reservations { get; }

    public IFineRepository Fines { get; }

    public Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        => _context.SaveChangesAsync(cancellationToken);
}
