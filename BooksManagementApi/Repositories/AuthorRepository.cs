using Microsoft.EntityFrameworkCore;
using BooksManagementApi.Data;
using BooksManagementApi.Models;

namespace BooksManagementApi.Repositories;

public class AuthorRepository : IAuthorRepository
{
    private readonly ApplicationDbContext _context;

    public AuthorRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<Author?> GetByIdAsync(Guid id)
    {
        return await _context.Authors
            .Include(a => a.Books)
            .FirstOrDefaultAsync(a => a.Id == id);
    }

    public async Task<(List<Author> Authors, int TotalCount)> GetAllAsync(int pageNumber, int pageSize)
    {
        var query = _context.Authors.AsQueryable();
        
        var totalCount = await query.CountAsync();
        
        var authors = await query
            .OrderBy(a => a.Name)
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        return (authors, totalCount);
    }

    public async Task<Author?> GetByNameAsync(string name)
    {
        return await _context.Authors
            .FirstOrDefaultAsync(a => a.Name == name);
    }

    public async Task<Author> CreateAsync(Author author)
    {
        _context.Authors.Add(author);
        await _context.SaveChangesAsync();
        return author;
    }

    public async Task<Author?> UpdateAsync(Author author)
    {
        var existing = await _context.Authors.FindAsync(author.Id);
        if (existing == null)
            return null;

        _context.Entry(existing).CurrentValues.SetValues(author);
        await _context.SaveChangesAsync();
        return existing;
    }

    public async Task<bool> DeleteAsync(Guid id)
    {
        var author = await _context.Authors.FindAsync(id);
        if (author == null)
            return false;

        _context.Authors.Remove(author);
        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<bool> ExistsAsync(Guid id)
    {
        return await _context.Authors.AnyAsync(a => a.Id == id);
    }
}
