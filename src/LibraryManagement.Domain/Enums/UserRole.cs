namespace LibraryManagement.Domain.Enums;

/// <summary>Perfiles soportados por el sistema.</summary>
public enum UserRole
{
    /// <summary>Administrador: gestiona libros, usuarios y toda la operación.</summary>
    Admin = 1,

    /// <summary>Lector: consulta el catálogo, toma préstamos y hace reservas.</summary>
    Reader = 2
}
