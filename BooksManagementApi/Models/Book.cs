namespace BooksManagementApi.Models;

public class Book
{
    public Guid Id { get; set; }
    public string Isbn { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public string CoverUrl { get; set; } = string.Empty;
    public int PublicationYear { get; set; }
    
    // Foreign key
    public Guid AuthorId { get; set; }
    
    // Navigation property
    public Author Author { get; set; } = null!;
}
