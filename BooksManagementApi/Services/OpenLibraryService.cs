using System.Text.Json;

namespace BooksManagementApi.Services;

public class OpenLibraryService : IOpenLibraryService
{
    private readonly IHttpClientFactory _httpClientFactory;
    private readonly ILogger<OpenLibraryService> _logger;

    public OpenLibraryService(IHttpClientFactory httpClientFactory, ILogger<OpenLibraryService> logger)
    {
        _httpClientFactory = httpClientFactory;
        _logger = logger;
    }

    public async Task<string> GetCoverUrlAsync(string isbn)
    {
        try
        {
            var client = _httpClientFactory.CreateClient();
            var url = $"https://openlibrary.org/api/books?bibkeys=ISBN:{isbn}&format=json&jscmd=data";

            var response = await client.GetAsync(url);
            response.EnsureSuccessStatusCode();

            var content = await response.Content.ReadAsStringAsync();
            
            if (string.IsNullOrWhiteSpace(content) || content == "{}")
            {
                _logger.LogWarning("No cover image found for ISBN: {Isbn}", isbn);
                return string.Empty;
            }

            // Parse JSON response
            using var doc = JsonDocument.Parse(content);
            var key = $"ISBN:{isbn}";
            
            if (doc.RootElement.TryGetProperty(key, out var bookData))
            {
                if (bookData.TryGetProperty("cover", out var cover))
                {
                    if (cover.TryGetProperty("large", out var large))
                    {
                        return large.GetString() ?? string.Empty;
                    }
                    else if (cover.TryGetProperty("medium", out var medium))
                    {
                        return medium.GetString() ?? string.Empty;
                    }
                    else if (cover.TryGetProperty("small", out var small))
                    {
                        return small.GetString() ?? string.Empty;
                    }
                }
            }

            _logger.LogWarning("No cover image available for ISBN: {Isbn}", isbn);
            return string.Empty;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error fetching cover URL for ISBN: {Isbn}", isbn);
            return string.Empty;
        }
    }
}
