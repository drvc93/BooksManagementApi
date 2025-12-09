using System.ComponentModel.DataAnnotations;

namespace BooksManagementApi.DTOs;

public class BookDto
{
    public Guid Id { get; set; }
    public string Isbn { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public string CoverUrl { get; set; } = string.Empty;
    public int PublicationYear { get; set; }
    public Guid AuthorId { get; set; }
    public string AuthorName { get; set; } = string.Empty;
}

public class CreateBookDto
{
    [Required(ErrorMessage = "ISBN is required")]
    [StringLength(20, MinimumLength = 10, ErrorMessage = "ISBN must be between 10 and 20 characters")]
    public string Isbn { get; set; } = string.Empty;

    [Required(ErrorMessage = "Title is required")]
    [StringLength(500, MinimumLength = 1, ErrorMessage = "Title must be between 1 and 500 characters")]
    public string Title { get; set; } = string.Empty;

    [Required(ErrorMessage = "Publication year is required")]
    [Range(1000, 9999, ErrorMessage = "Publication year must be a valid 4-digit year")]
    public int PublicationYear { get; set; }

    [Required(ErrorMessage = "Author ID is required")]
    public Guid AuthorId { get; set; }
}

public class UpdateBookDto
{
    [StringLength(20, MinimumLength = 10, ErrorMessage = "ISBN must be between 10 and 20 characters")]
    public string? Isbn { get; set; }

    [StringLength(500, MinimumLength = 1, ErrorMessage = "Title must be between 1 and 500 characters")]
    public string? Title { get; set; }

    [Range(1000, 9999, ErrorMessage = "Publication year must be a valid 4-digit year")]
    public int? PublicationYear { get; set; }

    public Guid? AuthorId { get; set; }
}

public class BookCsvRecord
{
    public string Isbn { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public int PublicationYear { get; set; }
    public string AuthorName { get; set; } = string.Empty;
}
