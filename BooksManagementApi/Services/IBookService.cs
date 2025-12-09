using BooksManagementApi.DTOs;

namespace BooksManagementApi.Services;

public interface IBookService
{
    Task<BookDto?> GetByIdAsync(Guid id);
    Task<PagedResultDto<BookDto>> GetAllAsync(int pageNumber, int pageSize, string? titleFilter = null, string? authorNameFilter = null);
    Task<bool> ValidateIsbnAsync(string isbn);
    Task<BookDto> CreateAsync(CreateBookDto createDto);
    Task<BookDto?> UpdateAsync(Guid id, UpdateBookDto updateDto);
    Task<bool> DeleteAsync(Guid id);
    Task<List<BookDto>> CreateManyAsync(List<BookCsvRecord> csvRecords);
}
