using LibraryManagement.Application.Common;
using LibraryManagement.Application.DTOs.Fines;
using LibraryManagement.Application.Interfaces;
using LibraryManagement.Domain.Enums;
using LibraryManagement.Domain.Exceptions;
using LibraryManagement.Domain.Interfaces;

namespace LibraryManagement.Application.Services;

/// <summary>Consulta y pago de multas por retraso en devoluciones.</summary>
public class FineService : IFineService
{
    private readonly IUnitOfWork _unitOfWork;

    public FineService(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<IReadOnlyList<FineDto>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        var fines = await _unitOfWork.Fines.GetAllWithDetailsAsync(cancellationToken);
        return fines.Select(f => f.ToDto()).ToList();
    }

    public async Task<IReadOnlyList<FineDto>> GetByUserAsync(int userId, CancellationToken cancellationToken = default)
    {
        var fines = await _unitOfWork.Fines.GetByUserAsync(userId, cancellationToken);
        return fines.Select(f => f.ToDto()).ToList();
    }

    public async Task<FineDto> PayAsync(int fineId, int requestingUserId, bool isAdmin, CancellationToken cancellationToken = default)
    {
        var fine = await _unitOfWork.Fines.GetWithDetailsAsync(fineId, cancellationToken)
            ?? throw new NotFoundException("Multa", fineId);

        if (!isAdmin && fine.UserId != requestingUserId)
        {
            throw new BusinessRuleException("Solo puede pagar sus propias multas.");
        }

        if (fine.Status == FineStatus.Paid)
        {
            throw new BusinessRuleException("Esta multa ya fue pagada.");
        }

        fine.Status = FineStatus.Paid;
        fine.PaidAt = DateTime.UtcNow;
        fine.UpdatedAt = fine.PaidAt;

        _unitOfWork.Fines.Update(fine);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return fine.ToDto();
    }
}
