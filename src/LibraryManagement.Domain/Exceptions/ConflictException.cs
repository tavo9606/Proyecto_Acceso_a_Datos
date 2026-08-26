namespace LibraryManagement.Domain.Exceptions;

/// <summary>
/// Se lanza cuando la operación choca con el estado actual de los datos
/// (p. ej. registrar un ISBN o un correo que ya existe).
/// </summary>
public class ConflictException : DomainException
{
    public ConflictException(string message) : base(message)
    {
    }
}
