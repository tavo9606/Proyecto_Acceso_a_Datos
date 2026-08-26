namespace LibraryManagement.Domain.Enums;

/// <summary>Estados posibles de una multa.</summary>
public enum FineStatus
{
    /// <summary>Multa generada y pendiente de pago.</summary>
    Pending = 1,

    /// <summary>Multa pagada.</summary>
    Paid = 2
}
