namespace LibraryManagement.Domain.Exceptions;

/// <summary>Se lanza cuando un recurso solicitado no existe.</summary>
public class NotFoundException : DomainException
{
    public NotFoundException(string resource, object key)
        : base($"{resource} con identificador '{key}' no fue encontrado.")
    {
    }

    public NotFoundException(string message) : base(message)
    {
    }
}
