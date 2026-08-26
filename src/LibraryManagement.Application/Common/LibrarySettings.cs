namespace LibraryManagement.Application.Common;

/// <summary>
/// Parámetros de negocio de la biblioteca, configurables en appsettings.json.
/// </summary>
public class LibrarySettings
{
    public const string SectionName = "LibrarySettings";

    /// <summary>Duración del préstamo en días.</summary>
    public int LoanPeriodDays { get; set; } = 14;

    /// <summary>Máximo de préstamos activos por usuario.</summary>
    public int MaxActiveLoansPerUser { get; set; } = 3;

    /// <summary>Vigencia de una reserva en días.</summary>
    public int ReservationPeriodDays { get; set; } = 3;

    /// <summary>Tarifa de multa por cada día de retraso.</summary>
    public decimal FineDailyRate { get; set; } = 1000m;
}
