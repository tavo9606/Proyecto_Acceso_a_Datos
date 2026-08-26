using LibraryManagement.Application.DTOs.Books;
using LibraryManagement.Application.DTOs.Fines;
using LibraryManagement.Application.DTOs.Loans;
using LibraryManagement.Application.DTOs.Reservations;
using LibraryManagement.Application.DTOs.Users;
using LibraryManagement.Domain.Entities;

namespace LibraryManagement.Application.Common;

/// <summary>
/// Mapeo manual entidad → DTO. Se prefiere sobre una librería de mapeo para
/// mantener las dependencias al mínimo y el mapeo explícito.
/// </summary>
public static class Mapping
{
    public static BookDto ToDto(this Book book) => new(
        book.Id,
        book.Title,
        book.Author,
        book.Isbn,
        book.Genre,
        book.PublicationYear,
        book.Description,
        book.TotalCopies,
        book.AvailableCopies);

    public static UserDto ToDto(this User user) => new(
        user.Id,
        user.FullName,
        user.Email,
        user.Role.ToString(),
        user.IsActive,
        user.CreatedAt);

    public static LoanDto ToDto(this Loan loan) => new(
        loan.Id,
        loan.BookId,
        loan.Book?.Title ?? string.Empty,
        loan.UserId,
        loan.User?.FullName ?? string.Empty,
        loan.LoanDate,
        loan.DueDate,
        loan.ReturnDate,
        loan.Status.ToString());

    public static ReservationDto ToDto(this Reservation reservation) => new(
        reservation.Id,
        reservation.BookId,
        reservation.Book?.Title ?? string.Empty,
        reservation.UserId,
        reservation.User?.FullName ?? string.Empty,
        reservation.ReservationDate,
        reservation.ExpirationDate,
        reservation.Status.ToString());

    public static FineDto ToDto(this Fine fine) => new(
        fine.Id,
        fine.LoanId,
        fine.UserId,
        fine.User?.FullName ?? string.Empty,
        fine.Loan?.Book?.Title ?? string.Empty,
        fine.Amount,
        fine.OverdueDays,
        fine.Status.ToString(),
        fine.CreatedAt,
        fine.PaidAt);
}
