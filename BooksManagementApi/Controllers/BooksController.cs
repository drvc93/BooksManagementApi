using System.Globalization;
using CsvHelper;
using CsvHelper.Configuration;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using BooksManagementApi.DTOs;
using BooksManagementApi.Services;

namespace BooksManagementApi.Controllers;

[ApiController]
[Route("[controller]")]
[Authorize]
public class BooksController : ControllerBase
{
    private readonly IBookService _bookService;
    private readonly ILogger<BooksController> _logger;

    public BooksController(IBookService bookService, ILogger<BooksController> logger)
    {
        _bookService = bookService;
        _logger = logger;
    }

    [HttpGet]
    public async Task<ActionResult<PagedResultDto<BookDto>>> GetAll(
        [FromQuery] int pageNumber = 1,
        [FromQuery] int pageSize = 10,
        [FromQuery] string? title = null,
        [FromQuery] string? authorName = null)
    {
        if (pageNumber < 1) pageNumber = 1;
        if (pageSize < 1 || pageSize > 100) pageSize = 10;

        var result = await _bookService.GetAllAsync(pageNumber, pageSize, title, authorName);
        return Ok(result);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<BookDto>> GetById(Guid id)
    {
        var book = await _bookService.GetByIdAsync(id);
        if (book == null)
        {
            return NotFound(new ProblemDetails
            {
                Status = 404,
                Title = "Not Found",
                Detail = $"Book with ID {id} not found"
            });
        }

        return Ok(book);
    }

    [HttpGet("validation/{isbn}")]
    public async Task<ActionResult<bool>> ValidateIsbn(string isbn)
    {
        var isValid = await _bookService.ValidateIsbnAsync(isbn);
        return Ok(new { isbn, isValid });
    }

    [HttpPost]
    public async Task<ActionResult<BookDto>> Create([FromBody] CreateBookDto createDto)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        try
        {
            var created = await _bookService.CreateAsync(createDto);
            return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new ProblemDetails
            {
                Status = 400,
                Title = "Bad Request",
                Detail = ex.Message
            });
        }
    }

    [HttpPatch("{id}")]
    public async Task<ActionResult<BookDto>> Update(Guid id, [FromBody] UpdateBookDto updateDto)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        try
        {
            var updated = await _bookService.UpdateAsync(id, updateDto);
            if (updated == null)
            {
                return NotFound(new ProblemDetails
                {
                    Status = 404,
                    Title = "Not Found",
                    Detail = $"Book with ID {id} not found"
                });
            }

            return Ok(updated);
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new ProblemDetails
            {
                Status = 400,
                Title = "Bad Request",
                Detail = ex.Message
            });
        }
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(Guid id)
    {
        var deleted = await _bookService.DeleteAsync(id);
        if (!deleted)
        {
            return NotFound(new ProblemDetails
            {
                Status = 404,
                Title = "Not Found",
                Detail = $"Book with ID {id} not found"
            });
        }

        return NoContent();
    }

    [HttpPost("masive")]
    public async Task<ActionResult<List<BookDto>>> UploadCsv(IFormFile file)
    {
        if (file == null || file.Length == 0)
        {
            return BadRequest(new ProblemDetails
            {
                Status = 400,
                Title = "Bad Request",
                Detail = "No file uploaded"
            });
        }

        if (!file.FileName.EndsWith(".csv", StringComparison.OrdinalIgnoreCase))
        {
            return BadRequest(new ProblemDetails
            {
                Status = 400,
                Title = "Bad Request",
                Detail = "File must be a CSV"
            });
        }

        try
        {
            var records = new List<BookCsvRecord>();

            using (var reader = new StreamReader(file.OpenReadStream()))
            using (var csv = new CsvReader(reader, new CsvConfiguration(CultureInfo.InvariantCulture)
            {
                HasHeaderRecord = true,
                MissingFieldFound = null
            }))
            {
                csv.Context.RegisterClassMap<BookCsvRecordMap>();
                records = csv.GetRecords<BookCsvRecord>().ToList();
            }

            if (!records.Any())
            {
                return BadRequest(new ProblemDetails
                {
                    Status = 400,
                    Title = "Bad Request",
                    Detail = "CSV file is empty or has no valid records"
                });
            }

            var created = await _bookService.CreateManyAsync(records);
            
            return Ok(new
            {
                totalRecords = records.Count,
                createdRecords = created.Count,
                books = created
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error processing CSV file");
            return BadRequest(new ProblemDetails
            {
                Status = 400,
                Title = "Bad Request",
                Detail = $"Error processing CSV file: {ex.Message}"
            });
        }
    }
}

public sealed class BookCsvRecordMap : ClassMap<BookCsvRecord>
{
    public BookCsvRecordMap()
    {
        Map(m => m.Isbn).Name("isbn");
        Map(m => m.Title).Name("title");
        Map(m => m.PublicationYear).Name("publicationYear");
        Map(m => m.AuthorName).Name("authorName");
    }
}
