using LibraryManagement.Application.Common;
using LibraryManagement.Application.DTOs.Reservations;
using LibraryManagement.Application.Interfaces;
using LibraryManagement.Domain.Entities;
using LibraryManagement.Domain.Enums;
using LibraryManagement.Domain.Exceptions;
using LibraryManagement.Domain.Interfaces;
using Microsoft.Extensions.Options;

namespace LibraryManagement.Application.Services;

/// <summary>Sistema de reservas para libros sin ejemplares disponibles.</summary>
public class ReservationService : IReservationService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly LibrarySettings _settings;

    public ReservationService(IUnitOfWork unitOfWork, IOptions<LibrarySettings> settings)
    {
        _unitOfWork = unitOfWork;
        _settings = settings.Value;
    }

    public async Task<ReservationDto> CreateAsync(CreateReservationRequest request, int userId, CancellationToken cancellationToken = default)
    {
        var user = await _unitOfWork.Users.GetByIdAsync(userId, cancellationToken)
            ?? throw new NotFoundException("Usuario", userId);

        if (!user.IsActive)
        {
            throw new BusinessRuleException("El usuario está desactivado y no puede crear reservas.");
        }

        var book = await _unitOfWork.Books.GetByIdAsync(request.BookId, cancellationToken)
            ?? throw new NotFoundException("Libro", request.BookId);

        if (book.AvailableCopies > 0)
        {
            throw new BusinessRuleException(
                $"El libro '{book.Title}' tiene ejemplares disponibles; puede solicitar el préstamo directamente.");
        }

        if (await _unitOfWork.Loans.HasActiveLoanForBookAsync(userId, request.BookId, cancellationToken))
        {
            throw new BusinessRuleException("Ya tiene un préstamo activo de este libro.");
        }

        if (await _unitOfWork.Reservations.HasActiveReservationAsync(userId, request.BookId, cancellationToken))
        {
            throw new BusinessRuleException("Ya tiene una reserva activa para este libro.");
        }

        var now = DateTime.UtcNow;
        var reservation = new Reservation
        {
            BookId = book.Id,
            UserId = userId,
            ReservationDate = now,
            ExpirationDate = now.AddDays(_settings.ReservationPeriodDays),
            Status = ReservationStatus.Active
        };

        await _unitOfWork.Reservations.AddAsync(reservation, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        reservation.Book = book;
        reservation.User = user;
        return reservation.ToDto();
    }

    public async Task<ReservationDto> CancelAsync(int reservationId, int requestingUserId, bool isAdmin, CancellationToken cancellationToken = default)
    {
        var reservation = await _unitOfWork.Reservations.GetWithDetailsAsync(reservationId, cancellationToken)
            ?? throw new NotFoundException("Reserva", reservationId);

        if (!isAdmin && reservation.UserId != requestingUserId)
        {
            throw new BusinessRuleException("Solo puede cancelar sus propias reservas.");
        }

        if (reservation.Status != ReservationStatus.Active)
        {
            throw new BusinessRuleException("Solo se pueden cancelar reservas activas.");
        }

        reservation.Status = ReservationStatus.Cancelled;
        reservation.UpdatedAt = DateTime.UtcNow;

        _unitOfWork.Reservations.Update(reservation);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return reservation.ToDto();
    }

    public async Task<IReadOnlyList<ReservationDto>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        var reservations = await _unitOfWork.Reservations.GetAllWithDetailsAsync(cancellationToken);
        return reservations.Select(r => r.ToDto()).ToList();
    }

    public async Task<IReadOnlyList<ReservationDto>> GetByUserAsync(int userId, CancellationToken cancellationToken = default)
    {
        var reservations = await _unitOfWork.Reservations.GetByUserAsync(userId, cancellationToken);
        return reservations.Select(r => r.ToDto()).ToList();
    }
}
