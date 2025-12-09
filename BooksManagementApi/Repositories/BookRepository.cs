using Microsoft.EntityFrameworkCore;
using BooksManagementApi.Data;
using BooksManagementApi.Models;

namespace BooksManagementApi.Repositories;

public class BookRepository : IBookRepository
{
    private readonly ApplicationDbContext _context;

    public BookRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<Book?> GetByIdAsync(Guid id)
    {
        return await _context.Books
            .Include(b => b.Author)
            .FirstOrDefaultAsync(b => b.Id == id);
    }

    public async Task<(List<Book> Books, int TotalCount)> GetAllAsync(
        int pageNumber, 
        int pageSize, 
        string? titleFilter = null, 
        string? authorNameFilter = null)
    {
        var query = _context.Books
            .Include(b => b.Author)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(titleFilter))
        {
            query = query.Where(b => b.Title.Contains(titleFilter));
        }

        if (!string.IsNullOrWhiteSpace(authorNameFilter))
        {
            query = query.Where(b => b.Author.Name.Contains(authorNameFilter));
        }

        var totalCount = await query.CountAsync();

        var books = await query
            .OrderBy(b => b.Title)
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        return (books, totalCount);
    }

    public async Task<Book?> GetByIsbnAsync(string isbn)
    {
        return await _context.Books
            .FirstOrDefaultAsync(b => b.Isbn == isbn);
    }

    public async Task<Book> CreateAsync(Book book)
    {
        _context.Books.Add(book);
        await _context.SaveChangesAsync();
        return book;
    }

    public async Task<Book?> UpdateAsync(Book book)
    {
        var existing = await _context.Books.FindAsync(book.Id);
        if (existing == null)
            return null;

        _context.Entry(existing).CurrentValues.SetValues(book);
        await _context.SaveChangesAsync();
        return existing;
    }

    public async Task<bool> DeleteAsync(Guid id)
    {
        var book = await _context.Books.FindAsync(id);
        if (book == null)
            return false;

        _context.Books.Remove(book);
        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<List<Book>> CreateManyAsync(List<Book> books)
    {
        _context.Books.AddRange(books);
        await _context.SaveChangesAsync();
        return books;
    }
}
