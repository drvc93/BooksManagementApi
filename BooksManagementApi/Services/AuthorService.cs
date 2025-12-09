using BooksManagementApi.DTOs;
using BooksManagementApi.Models;
using BooksManagementApi.Repositories;

namespace BooksManagementApi.Services;

public class AuthorService : IAuthorService
{
    private readonly IAuthorRepository _repository;
    private readonly IStringNormalizationService _normalizationService;
    private readonly ILogger<AuthorService> _logger;

    public AuthorService(
        IAuthorRepository repository,
        IStringNormalizationService normalizationService,
        ILogger<AuthorService> logger)
    {
        _repository = repository;
        _normalizationService = normalizationService;
        _logger = logger;
    }

    public async Task<AuthorDto?> GetByIdAsync(Guid id)
    {
        var author = await _repository.GetByIdAsync(id);
        return author == null ? null : MapToDto(author);
    }

    public async Task<PagedResultDto<AuthorDto>> GetAllAsync(int pageNumber, int pageSize)
    {
        var (authors, totalCount) = await _repository.GetAllAsync(pageNumber, pageSize);

        return new PagedResultDto<AuthorDto>
        {
            Items = authors.Select(MapToDto).ToList(),
            TotalCount = totalCount,
            PageNumber = pageNumber,
            PageSize = pageSize
        };
    }

    public async Task<AuthorDto> CreateAsync(CreateAuthorDto createDto)
    {
        var normalizedName = _normalizationService.Normalize(createDto.Name);

        var author = new Author
        {
            Id = Guid.NewGuid(),
            Name = normalizedName,
            BirthDate = createDto.BirthDate
        };

        var created = await _repository.CreateAsync(author);
        _logger.LogInformation("Author created: {AuthorId} - {AuthorName}", created.Id, created.Name);

        return MapToDto(created);
    }

    public async Task<AuthorDto?> UpdateAsync(Guid id, UpdateAuthorDto updateDto)
    {
        var existing = await _repository.GetByIdAsync(id);
        if (existing == null)
        {
            _logger.LogWarning("Author not found: {AuthorId}", id);
            return null;
        }

        if (!string.IsNullOrWhiteSpace(updateDto.Name))
        {
            existing.Name = _normalizationService.Normalize(updateDto.Name);
        }

        if (updateDto.BirthDate.HasValue)
        {
            existing.BirthDate = updateDto.BirthDate.Value;
        }

        var updated = await _repository.UpdateAsync(existing);
        if (updated == null)
            return null;

        _logger.LogInformation("Author updated: {AuthorId}", id);
        return MapToDto(updated);
    }

    public async Task<bool> DeleteAsync(Guid id)
    {
        var deleted = await _repository.DeleteAsync(id);
        if (deleted)
        {
            _logger.LogInformation("Author deleted: {AuthorId}", id);
        }
        else
        {
            _logger.LogWarning("Author not found for deletion: {AuthorId}", id);
        }
        return deleted;
    }

    private static AuthorDto MapToDto(Author author)
    {
        return new AuthorDto
        {
            Id = author.Id,
            Name = author.Name,
            BirthDate = author.BirthDate
        };
    }
}
