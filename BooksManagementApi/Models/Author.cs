namespace BooksManagementApi.Models;

public class Author
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public DateTime BirthDate { get; set; }
    
    // Navigation property
    public ICollection<Book> Books { get; set; } = new List<Book>();
}
