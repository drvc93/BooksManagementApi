using BooksManagementApi.Models;

namespace BooksManagementApi.Repositories;

public interface IAuthorRepository
{
    Task<Author?> GetByIdAsync(Guid id);
    Task<(List<Author> Authors, int TotalCount)> GetAllAsync(int pageNumber, int pageSize);
    Task<Author?> GetByNameAsync(string name);
    Task<Author> CreateAsync(Author author);
    Task<Author?> UpdateAsync(Author author);
    Task<bool> DeleteAsync(Guid id);
    Task<bool> ExistsAsync(Guid id);
}
