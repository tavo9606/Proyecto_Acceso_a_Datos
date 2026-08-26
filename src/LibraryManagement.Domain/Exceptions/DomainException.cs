namespace LibraryManagement.Domain.Exceptions;

/// <summary>Excepción base para errores de negocio del dominio.</summary>
public class DomainException : Exception
{
    public DomainException(string message) : base(message)
    {
    }
}
