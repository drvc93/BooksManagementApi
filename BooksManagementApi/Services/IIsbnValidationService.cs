namespace BooksManagementApi.Services;

public interface IIsbnValidationService
{
    Task<bool> ValidateIsbnAsync(string isbn);
}
