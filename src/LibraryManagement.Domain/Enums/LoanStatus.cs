namespace LibraryManagement.Domain.Enums;

/// <summary>Estados posibles de un préstamo.</summary>
public enum LoanStatus
{
    /// <summary>Préstamo vigente, el libro está en poder del lector.</summary>
    Active = 1,

    /// <summary>El libro fue devuelto.</summary>
    Returned = 2,

    /// <summary>Préstamo vencido sin devolución.</summary>
    Overdue = 3
}
