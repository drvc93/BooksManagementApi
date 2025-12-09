namespace BooksManagementApi.Services;

public interface IOpenLibraryService
{
    Task<string> GetCoverUrlAsync(string isbn);
}
