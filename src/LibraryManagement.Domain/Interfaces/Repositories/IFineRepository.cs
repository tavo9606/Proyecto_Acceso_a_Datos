using LibraryManagement.Domain.Entities;

namespace LibraryManagement.Domain.Interfaces.Repositories;

/// <summary>Repositorio de multas.</summary>
public interface IFineRepository : IRepository<Fine>
{
    Task<Fine?> GetWithDetailsAsync(int id, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<Fine>> GetByUserAsync(int userId, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<Fine>> GetAllWithDetailsAsync(CancellationToken cancellationToken = default);

    Task<bool> HasPendingFinesAsync(int userId, CancellationToken cancellationToken = default);
}
