using LibraryManagement.Domain.Interfaces.Repositories;

namespace LibraryManagement.Domain.Interfaces;

/// <summary>
/// Unidad de trabajo: agrupa los repositorios y confirma los cambios en una
/// única transacción lógica contra la base de datos.
/// </summary>
public interface IUnitOfWork
{
    IBookRepository Books { get; }

    IUserRepository Users { get; }

    ILoanRepository Loans { get; }

    IReservationRepository Reservations { get; }

    IFineRepository Fines { get; }

    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}
