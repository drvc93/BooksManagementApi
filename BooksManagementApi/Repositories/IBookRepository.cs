using BooksManagementApi.Models;

namespace BooksManagementApi.Repositories;

public interface IBookRepository
{
    Task<Book?> GetByIdAsync(Guid id);
    Task<(List<Book> Books, int TotalCount)> GetAllAsync(int pageNumber, int pageSize, string? titleFilter = null, string? authorNameFilter = null);
    Task<Book?> GetByIsbnAsync(string isbn);
    Task<Book> CreateAsync(Book book);
    Task<Book?> UpdateAsync(Book book);
    Task<bool> DeleteAsync(Guid id);
    Task<List<Book>> CreateManyAsync(List<Book> books);
}
