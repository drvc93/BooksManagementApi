using BooksManagementApi.DTOs;

namespace BooksManagementApi.Services;

public interface IAuthorService
{
    Task<AuthorDto?> GetByIdAsync(Guid id);
    Task<PagedResultDto<AuthorDto>> GetAllAsync(int pageNumber, int pageSize);
    Task<AuthorDto> CreateAsync(CreateAuthorDto createDto);
    Task<AuthorDto?> UpdateAsync(Guid id, UpdateAuthorDto updateDto);
    Task<bool> DeleteAsync(Guid id);
}
