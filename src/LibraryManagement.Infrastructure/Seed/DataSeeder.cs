using LibraryManagement.Application.Interfaces;
using LibraryManagement.Domain.Entities;
using LibraryManagement.Domain.Enums;
using LibraryManagement.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;

namespace LibraryManagement.Infrastructure.Seed;

/// <summary>
/// Datos iniciales: usuario administrador y un catálogo de ejemplo.
/// Es idempotente: no duplica datos si ya existen.
/// </summary>
public class DataSeeder
{
    private readonly LibraryDbContext _context;
    private readonly IPasswordHasher _passwordHasher;
    private readonly IConfiguration _configuration;
    private readonly ILogger<DataSeeder> _logger;

    public DataSeeder(
        LibraryDbContext context,
        IPasswordHasher passwordHasher,
        IConfiguration configuration,
        ILogger<DataSeeder> logger)
    {
        _context = context;
        _passwordHasher = passwordHasher;
        _configuration = configuration;
        _logger = logger;
    }

    public async Task SeedAsync(CancellationToken cancellationToken = default)
    {
        if (!await _context.Users.AnyAsync(u => u.Role == UserRole.Admin, cancellationToken))
        {
            var adminEmail = _configuration["Seed:AdminEmail"] ?? "admin@biblioteca.com";
            var adminPassword = _configuration["Seed:AdminPassword"] ?? "Admin123*";

            _context.Users.Add(new User
            {
                FullName = "Administrador del Sistema",
                Email = adminEmail,
                PasswordHash = _passwordHasher.Hash(adminPassword),
                Role = UserRole.Admin
            });

            _logger.LogInformation("Usuario administrador inicial creado ({Email}).", adminEmail);
        }

        if (!await _context.Books.AnyAsync(cancellationToken))
        {
            _context.Books.AddRange(
                NewBook("Cien años de soledad", "Gabriel García Márquez", "978-0307474728", "Novela", 1967, 3),
                NewBook("El amor en los tiempos del cólera", "Gabriel García Márquez", "978-0307389732", "Novela", 1985, 2),
                NewBook("La vorágine", "José Eustasio Rivera", "978-9583001521", "Novela", 1924, 2),
                NewBook("Breve historia del tiempo", "Stephen Hawking", "978-0553380163", "Ciencia", 1988, 2),
                NewBook("Cosmos", "Carl Sagan", "978-0345539434", "Ciencia", 1980, 1),
                NewBook("Sapiens: De animales a dioses", "Yuval Noah Harari", "978-0062316097", "Historia", 2011, 2),
                NewBook("Clean Code", "Robert C. Martin", "978-0132350884", "Tecnología", 2008, 2),
                NewBook("The Pragmatic Programmer", "Andrew Hunt y David Thomas", "978-0201616224", "Tecnología", 1999, 1));

            _logger.LogInformation("Catálogo de libros de ejemplo creado.");
        }

        await _context.SaveChangesAsync(cancellationToken);
    }

    private static Book NewBook(string title, string author, string isbn, string genre, int year, int copies) => new()
    {
        Title = title,
        Author = author,
        Isbn = isbn,
        Genre = genre,
        PublicationYear = year,
        TotalCopies = copies,
        AvailableCopies = copies
    };
}
