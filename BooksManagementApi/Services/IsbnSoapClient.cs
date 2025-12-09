using BooksManagementApi.Services.Generated;

namespace BooksManagementApi.Services;

public class IsbnSoapClient
{
    private readonly ILogger<IsbnSoapClient> _logger;

    public IsbnSoapClient(ILogger<IsbnSoapClient> logger)
    {
        _logger = logger;
    }

    public async Task<bool> IsValidIsbn10Async(string isbn)
    {
        using var client = new SBNServiceSoapTypeClient(
            SBNServiceSoapTypeClient.EndpointConfiguration.ISBNServiceSoap12);

        try
        {
            _logger.LogDebug("Calling SOAP service IsValidISBN10 for ISBN {Isbn}", isbn);
            var response = await client.IsValidISBN10Async(isbn);
            var result = response.Body.IsValidISBN10Result;
            _logger.LogDebug("SOAP service IsValidISBN10 returned: {Result}", result);
            return result;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error calling SOAP service IsValidISBN10 for ISBN {Isbn}", isbn);
            throw;
        }
    }

    public async Task<bool> IsValidIsbn13Async(string isbn)
    {
        using var client = new SBNServiceSoapTypeClient(
            SBNServiceSoapTypeClient.EndpointConfiguration.ISBNServiceSoap12);

        try
        {
            _logger.LogDebug("Calling SOAP service IsValidISBN13 for ISBN {Isbn}", isbn);
            var response = await client.IsValidISBN13Async(isbn);
            var result = response.Body.IsValidISBN13Result;
            _logger.LogDebug("SOAP service IsValidISBN13 returned: {Result}", result);
            return result;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error calling SOAP service IsValidISBN13 for ISBN {Isbn}", isbn);
            throw;
        }
    }
}

