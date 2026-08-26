namespace LibraryManagement.Application.DTOs.Reservations;

/// <summary>Representación de una reserva.</summary>
public record ReservationDto(
    int Id,
    int BookId,
    string BookTitle,
    int UserId,
    string UserFullName,
    DateTime ReservationDate,
    DateTime ExpirationDate,
    string Status);
