using LibraryManagement.Application.Common;
using LibraryManagement.Application.DTOs.Loans;
using LibraryManagement.Application.Interfaces;
using LibraryManagement.Domain.Entities;
using LibraryManagement.Domain.Enums;
using LibraryManagement.Domain.Exceptions;
using LibraryManagement.Domain.Interfaces;
using Microsoft.Extensions.Options;

namespace LibraryManagement.Application.Services;

/// <summary>
/// Préstamos y devoluciones. Aplica las reglas de negocio de disponibilidad,
/// límites por usuario, multas por retraso y prioridad de reservas.
/// </summary>
public class LoanService : ILoanService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly LibrarySettings _settings;

    public LoanService(IUnitOfWork unitOfWork, IOptions<LibrarySettings> settings)
    {
        _unitOfWork = unitOfWork;
        _settings = settings.Value;
    }

    public async Task<LoanDto> CreateAsync(CreateLoanRequest request, int requestingUserId, bool isAdmin, CancellationToken cancellationToken = default)
    {
        // Un lector solo puede prestarse a sí mismo; un administrador puede
        // registrar el préstamo a nombre de cualquier usuario.
        var targetUserId = request.UserId ?? requestingUserId;
        if (!isAdmin && targetUserId != requestingUserId)
        {
            throw new BusinessRuleException("Solo un administrador puede registrar préstamos a nombre de otro usuario.");
        }

        var user = await _unitOfWork.Users.GetByIdAsync(targetUserId, cancellationToken)
            ?? throw new NotFoundException("Usuario", targetUserId);

        if (!user.IsActive)
        {
            throw new BusinessRuleException("El usuario está desactivado y no puede tomar préstamos.");
        }

        var book = await _unitOfWork.Books.GetByIdAsync(request.BookId, cancellationToken)
            ?? throw new NotFoundException("Libro", request.BookId);

        if (book.AvailableCopies <= 0)
        {
            throw new BusinessRuleException(
                $"El libro '{book.Title}' no tiene ejemplares disponibles. Puede crear una reserva.");
        }

        if (await _unitOfWork.Fines.HasPendingFinesAsync(targetUserId, cancellationToken))
        {
            throw new BusinessRuleException("El usuario tiene multas pendientes de pago y no puede tomar préstamos.");
        }

        var activeLoans = await _unitOfWork.Loans.CountActiveByUserAsync(targetUserId, cancellationToken);
        if (activeLoans >= _settings.MaxActiveLoansPerUser)
        {
            throw new BusinessRuleException(
                $"El usuario ya alcanzó el máximo de {_settings.MaxActiveLoansPerUser} préstamos activos.");
        }

        if (await _unitOfWork.Loans.HasActiveLoanForBookAsync(targetUserId, request.BookId, cancellationToken))
        {
            throw new BusinessRuleException("El usuario ya tiene un préstamo activo de este libro.");
        }

        // Si el libro tiene reservas activas, la copia disponible se respeta
        // para la cola de reservas: solo puede prestarse al primero de la cola.
        var oldestReservation = await _unitOfWork.Reservations.GetOldestActiveForBookAsync(request.BookId, cancellationToken);
        if (oldestReservation is not null && oldestReservation.UserId != targetUserId)
        {
            throw new BusinessRuleException(
                "Los ejemplares disponibles de este libro están reservados por otros usuarios.");
        }

        var now = DateTime.UtcNow;
        var loan = new Loan
        {
            BookId = book.Id,
            UserId = targetUserId,
            LoanDate = now,
            DueDate = now.AddDays(_settings.LoanPeriodDays),
            Status = LoanStatus.Active
        };

        book.AvailableCopies--;
        book.UpdatedAt = now;

        // Si quien toma el préstamo tenía la reserva, esta se marca cumplida.
        if (oldestReservation is not null && oldestReservation.UserId == targetUserId)
        {
            oldestReservation.Status = ReservationStatus.Fulfilled;
            oldestReservation.UpdatedAt = now;
            _unitOfWork.Reservations.Update(oldestReservation);
        }

        await _unitOfWork.Loans.AddAsync(loan, cancellationToken);
        _unitOfWork.Books.Update(book);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        loan.Book = book;
        loan.User = user;
        return loan.ToDto();
    }

    public async Task<ReturnLoanResponse> ReturnAsync(int loanId, int requestingUserId, bool isAdmin, CancellationToken cancellationToken = default)
    {
        var loan = await _unitOfWork.Loans.GetWithDetailsAsync(loanId, cancellationToken)
            ?? throw new NotFoundException("Préstamo", loanId);

        if (!isAdmin && loan.UserId != requestingUserId)
        {
            throw new BusinessRuleException("Solo puede devolver sus propios préstamos.");
        }

        if (loan.Status == LoanStatus.Returned)
        {
            throw new BusinessRuleException("Este préstamo ya fue devuelto.");
        }

        var now = DateTime.UtcNow;
        loan.ReturnDate = now;
        loan.Status = LoanStatus.Returned;
        loan.UpdatedAt = now;

        loan.Book.AvailableCopies++;
        loan.Book.UpdatedAt = now;

        // Multa por devolución tardía: tarifa diaria x días de retraso.
        Fine? fine = null;
        var overdueDays = (int)Math.Ceiling((now - loan.DueDate).TotalDays);
        if (overdueDays > 0)
        {
            fine = new Fine
            {
                LoanId = loan.Id,
                UserId = loan.UserId,
                OverdueDays = overdueDays,
                Amount = overdueDays * _settings.FineDailyRate,
                Status = FineStatus.Pending
            };
            await _unitOfWork.Fines.AddAsync(fine, cancellationToken);
        }

        _unitOfWork.Loans.Update(loan);
        _unitOfWork.Books.Update(loan.Book);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        if (fine is not null)
        {
            fine.User = loan.User;
            fine.Loan = loan;
        }

        return new ReturnLoanResponse(loan.ToDto(), fine?.ToDto());
    }

    public async Task<LoanDto> GetByIdAsync(int loanId, int requestingUserId, bool isAdmin, CancellationToken cancellationToken = default)
    {
        var loan = await _unitOfWork.Loans.GetWithDetailsAsync(loanId, cancellationToken)
            ?? throw new NotFoundException("Préstamo", loanId);

        if (!isAdmin && loan.UserId != requestingUserId)
        {
            throw new BusinessRuleException("No tiene permisos para consultar este préstamo.");
        }

        return loan.ToDto();
    }

    public async Task<IReadOnlyList<LoanDto>> GetAllAsync(LoanStatus? status, CancellationToken cancellationToken = default)
    {
        var loans = await _unitOfWork.Loans.GetByStatusAsync(status, cancellationToken);
        return loans.Select(l => l.ToDto()).ToList();
    }

    public async Task<IReadOnlyList<LoanDto>> GetByUserAsync(int userId, CancellationToken cancellationToken = default)
    {
        var loans = await _unitOfWork.Loans.GetByUserAsync(userId, cancellationToken);
        return loans.Select(l => l.ToDto()).ToList();
    }
}
