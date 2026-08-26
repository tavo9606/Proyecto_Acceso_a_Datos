namespace LibraryManagement.Domain.Exceptions;

/// <summary>
/// Se lanza cuando una operación viola una regla de negocio
/// (p. ej. prestar un libro sin ejemplares disponibles).
/// </summary>
public class BusinessRuleException : DomainException
{
    public BusinessRuleException(string message) : base(message)
    {
    }
}
