namespace LibraryManagement.Domain.Enums;

/// <summary>Estados posibles de una reserva.</summary>
public enum ReservationStatus
{
    /// <summary>Reserva vigente a la espera de disponibilidad del libro.</summary>
    Active = 1,

    /// <summary>La reserva terminó en préstamo.</summary>
    Fulfilled = 2,

    /// <summary>La reserva fue cancelada por el usuario o un administrador.</summary>
    Cancelled = 3,

    /// <summary>La reserva venció sin ser utilizada.</summary>
    Expired = 4
}
