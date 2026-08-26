using LibraryManagement.Application.Common;
using LibraryManagement.Application.DTOs.Books;
using LibraryManagement.Application.Interfaces;
using LibraryManagement.Domain.Entities;
using LibraryManagement.Domain.Enums;
using LibraryManagement.Domain.Exceptions;
using LibraryManagement.Domain.Interfaces;

namespace LibraryManagement.Application.Services;

/// <summary>Gestión del catálogo de libros y su inventario.</summary>
public class BookService : IBookService
{
    private readonly IUnitOfWork _unitOfWork;

    public BookService(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<PagedResult<BookDto>> SearchAsync(BookSearchParams searchParams, CancellationToken cancellationToken = default)
    {
        var page = Math.Max(searchParams.Page, 1);
        var pageSize = Math.Clamp(searchParams.PageSize, 1, 100);

        var (items, totalCount) = await _unitOfWork.Books.SearchAsync(
            searchParams.Title,
            searchParams.Author,
            searchParams.Genre,
            searchParams.Isbn,
            searchParams.AvailableOnly,
            page,
            pageSize,
            cancellationToken);

        return new PagedResult<BookDto>
        {
            Items = items.Select(b => b.ToDto()).ToList(),
            Page = page,
            PageSize = pageSize,
            TotalCount = totalCount
        };
    }

    public async Task<BookDto> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        var book = await _unitOfWork.Books.GetByIdAsync(id, cancellationToken)
            ?? throw new NotFoundException("Libro", id);

        return book.ToDto();
    }

    public async Task<BookDto> CreateAsync(CreateBookRequest request, CancellationToken cancellationToken = default)
    {
        var isbn = request.Isbn.Trim();

        if (await _unitOfWork.Books.GetByIsbnAsync(isbn, cancellationToken) is not null)
        {
            throw new ConflictException($"Ya existe un libro con el ISBN '{isbn}'.");
        }

        var book = new Book
        {
            Title = request.Title.Trim(),
            Author = request.Author.Trim(),
            Isbn = isbn,
            Genre = request.Genre.Trim(),
            PublicationYear = request.PublicationYear,
            Description = request.Description?.Trim(),
            TotalCopies = request.TotalCopies,
            AvailableCopies = request.TotalCopies
        };

        await _unitOfWork.Books.AddAsync(book, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return book.ToDto();
    }

    public async Task<BookDto> UpdateAsync(int id, UpdateBookRequest request, CancellationToken cancellationToken = default)
    {
        var book = await _unitOfWork.Books.GetByIdAsync(id, cancellationToken)
            ?? throw new NotFoundException("Libro", id);

        var isbn = request.Isbn.Trim();
        var existingByIsbn = await _unitOfWork.Books.GetByIsbnAsync(isbn, cancellationToken);
        if (existingByIsbn is not null && existingByIsbn.Id != id)
        {
            throw new ConflictException($"Ya existe otro libro con el ISBN '{isbn}'.");
        }

        book.Title = request.Title.Trim();
        book.Author = request.Author.Trim();
        book.Isbn = isbn;
        book.Genre = request.Genre.Trim();
        book.PublicationYear = request.PublicationYear;
        book.Description = request.Description?.Trim();
        book.UpdatedAt = DateTime.UtcNow;

        _unitOfWork.Books.Update(book);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return book.ToDto();
    }

    public async Task DeleteAsync(int id, CancellationToken cancellationToken = default)
    {
        var book = await _unitOfWork.Books.GetByIdAsync(id, cancellationToken)
            ?? throw new NotFoundException("Libro", id);

        var hasActiveLoans = await _unitOfWork.Loans.ExistsAsync(
            l => l.BookId == id && l.Status == LoanStatus.Active, cancellationToken);

        if (hasActiveLoans)
        {
            throw new BusinessRuleException("No se puede eliminar un libro con préstamos activos.");
        }

        _unitOfWork.Books.Remove(book);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
    }

    public async Task<BookDto> UpdateInventoryAsync(int id, UpdateInventoryRequest request, CancellationToken cancellationToken = default)
    {
        var book = await _unitOfWork.Books.GetByIdAsync(id, cancellationToken)
            ?? throw new NotFoundException("Libro", id);

        var borrowedCopies = book.TotalCopies - book.AvailableCopies;

        if (request.TotalCopies < borrowedCopies)
        {
            throw new BusinessRuleException(
                $"No es posible reducir el inventario a {request.TotalCopies}: hay {borrowedCopies} ejemplar(es) prestado(s).");
        }

        book.TotalCopies = request.TotalCopies;
        book.AvailableCopies = request.TotalCopies - borrowedCopies;
        book.UpdatedAt = DateTime.UtcNow;

        _unitOfWork.Books.Update(book);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return book.ToDto();
    }
}
