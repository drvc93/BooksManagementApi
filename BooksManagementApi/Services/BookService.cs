using BooksManagementApi.DTOs;
using BooksManagementApi.Models;
using BooksManagementApi.Repositories;

namespace BooksManagementApi.Services;

public class BookService : IBookService
{
    private readonly IBookRepository _bookRepository;
    private readonly IAuthorRepository _authorRepository;
    private readonly IIsbnValidationService _isbnValidationService;
    private readonly IOpenLibraryService _openLibraryService;
    private readonly IStringNormalizationService _normalizationService;
    private readonly ILogger<BookService> _logger;

    public BookService(
        IBookRepository bookRepository,
        IAuthorRepository authorRepository,
        IIsbnValidationService isbnValidationService,
        IOpenLibraryService openLibraryService,
        IStringNormalizationService normalizationService,
        ILogger<BookService> logger)
    {
        _bookRepository = bookRepository;
        _authorRepository = authorRepository;
        _isbnValidationService = isbnValidationService;
        _openLibraryService = openLibraryService;
        _normalizationService = normalizationService;
        _logger = logger;
    }

    public async Task<BookDto?> GetByIdAsync(Guid id)
    {
        var book = await _bookRepository.GetByIdAsync(id);
        return book == null ? null : MapToDto(book);
    }

    public async Task<PagedResultDto<BookDto>> GetAllAsync(
        int pageNumber, 
        int pageSize, 
        string? titleFilter = null, 
        string? authorNameFilter = null)
    {
        var (books, totalCount) = await _bookRepository.GetAllAsync(
            pageNumber, 
            pageSize, 
            titleFilter, 
            authorNameFilter);

        return new PagedResultDto<BookDto>
        {
            Items = books.Select(MapToDto).ToList(),
            TotalCount = totalCount,
            PageNumber = pageNumber,
            PageSize = pageSize
        };
    }

    public async Task<bool> ValidateIsbnAsync(string isbn)
    {
        return await _isbnValidationService.ValidateIsbnAsync(isbn);
    }

    public async Task<BookDto> CreateAsync(CreateBookDto createDto)
    {
        if (!await _authorRepository.ExistsAsync(createDto.AuthorId))
        {
            throw new InvalidOperationException($"Author with ID {createDto.AuthorId} does not exist");
        }

        var isValidIsbn = await _isbnValidationService.ValidateIsbnAsync(createDto.Isbn);
        if (!isValidIsbn)
        {
            throw new InvalidOperationException($"Invalid ISBN: {createDto.Isbn}");
        }

        var coverUrl = await _openLibraryService.GetCoverUrlAsync(createDto.Isbn);

        var normalizedTitle = _normalizationService.Normalize(createDto.Title);

        var book = new Book
        {
            Id = Guid.NewGuid(),
            Isbn = createDto.Isbn,
            Title = normalizedTitle,
            CoverUrl = coverUrl,
            PublicationYear = createDto.PublicationYear,
            AuthorId = createDto.AuthorId
        };

        var created = await _bookRepository.CreateAsync(book);
        _logger.LogInformation("Book created: {BookId} - {BookTitle}", created.Id, created.Title);

        var author = await _authorRepository.GetByIdAsync(created.AuthorId);
        created.Author = author!;

        return MapToDto(created);
    }

    public async Task<BookDto?> UpdateAsync(Guid id, UpdateBookDto updateDto)
    {
        var existing = await _bookRepository.GetByIdAsync(id);
        if (existing == null)
        {
            _logger.LogWarning("Book not found: {BookId}", id);
            return null;
        }

        if (!string.IsNullOrWhiteSpace(updateDto.Isbn) && updateDto.Isbn != existing.Isbn)
        {
            var isValidIsbn = await _isbnValidationService.ValidateIsbnAsync(updateDto.Isbn);
            if (!isValidIsbn)
            {
                throw new InvalidOperationException($"Invalid ISBN: {updateDto.Isbn}");
            }
            existing.Isbn = updateDto.Isbn;
            
            var coverUrl = await _openLibraryService.GetCoverUrlAsync(updateDto.Isbn);
            existing.CoverUrl = coverUrl;
        }

        if (!string.IsNullOrWhiteSpace(updateDto.Title))
        {
            existing.Title = _normalizationService.Normalize(updateDto.Title);
        }

        if (updateDto.PublicationYear.HasValue)
        {
            existing.PublicationYear = updateDto.PublicationYear.Value;
        }

        if (updateDto.AuthorId.HasValue && updateDto.AuthorId.Value != existing.AuthorId)
        {
            if (!await _authorRepository.ExistsAsync(updateDto.AuthorId.Value))
            {
                throw new InvalidOperationException($"Author with ID {updateDto.AuthorId.Value} does not exist");
            }
            existing.AuthorId = updateDto.AuthorId.Value;
        }

        var updated = await _bookRepository.UpdateAsync(existing);
        if (updated == null)
            return null;

        _logger.LogInformation("Book updated: {BookId}", id);
        
        var bookWithAuthor = await _bookRepository.GetByIdAsync(id);
        return MapToDto(bookWithAuthor!);
    }

    public async Task<bool> DeleteAsync(Guid id)
    {
        var deleted = await _bookRepository.DeleteAsync(id);
        if (deleted)
        {
            _logger.LogInformation("Book deleted: {BookId}", id);
        }
        else
        {
            _logger.LogWarning("Book not found for deletion: {BookId}", id);
        }
        return deleted;
    }

    public async Task<List<BookDto>> CreateManyAsync(List<BookCsvRecord> csvRecords)
    {
        var books = new List<Book>();

        foreach (var record in csvRecords)
        {
            try
            {
                var isValidIsbn = await _isbnValidationService.ValidateIsbnAsync(record.Isbn);
                if (!isValidIsbn)
                {
                    _logger.LogWarning("Invalid ISBN in CSV: {Isbn}", record.Isbn);
                    continue;
                }

                var normalizedAuthorName = _normalizationService.Normalize(record.AuthorName);
                var author = await _authorRepository.GetByNameAsync(normalizedAuthorName);
                
                if (author == null)
                {
                    author = new Author
                    {
                        Id = Guid.NewGuid(),
                        Name = normalizedAuthorName,
                        BirthDate = DateTime.UtcNow.AddYears(-50)
                    };
                    author = await _authorRepository.CreateAsync(author);
                    _logger.LogInformation("Author created from CSV: {AuthorName}", author.Name);
                }

                var coverUrl = await _openLibraryService.GetCoverUrlAsync(record.Isbn);

                var normalizedTitle = _normalizationService.Normalize(record.Title);

                var book = new Book
                {
                    Id = Guid.NewGuid(),
                    Isbn = record.Isbn,
                    Title = normalizedTitle,
                    CoverUrl = coverUrl,
                    PublicationYear = record.PublicationYear,
                    AuthorId = author.Id,
                    Author = author
                };

                books.Add(book);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error processing CSV record: {Isbn}", record.Isbn);
            }
        }

        if (books.Any())
        {
            var created = await _bookRepository.CreateManyAsync(books);
            _logger.LogInformation("Created {Count} books from CSV", created.Count);
            return created.Select(MapToDto).ToList();
        }

        return new List<BookDto>();
    }

    private static BookDto MapToDto(Book book)
    {
        return new BookDto
        {
            Id = book.Id,
            Isbn = book.Isbn,
            Title = book.Title,
            CoverUrl = book.CoverUrl,
            PublicationYear = book.PublicationYear,
            AuthorId = book.AuthorId,
            AuthorName = book.Author?.Name ?? string.Empty
        };
    }
}
