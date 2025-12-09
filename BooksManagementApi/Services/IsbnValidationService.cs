using System.Text.RegularExpressions;

namespace BooksManagementApi.Services;

public class IsbnValidationService : IIsbnValidationService
{
    private readonly IsbnSoapClient _soapClient;
    private readonly ILogger<IsbnValidationService> _logger;

    public IsbnValidationService(IsbnSoapClient soapClient, ILogger<IsbnValidationService> logger)
    {
        _soapClient = soapClient;
        _logger = logger;
    }

    public async Task<bool> ValidateIsbnAsync(string isbn)
    {
        if (string.IsNullOrWhiteSpace(isbn))
            return false;

        var cleanIsbn = isbn.Replace("-", "").Replace(" ", "");

        if (!IsValidIsbnFormat(cleanIsbn))
        {
            _logger.LogWarning("ISBN {Isbn} has invalid format", isbn);
            return false;
        }

        try
        {
            bool result;
            
            if (cleanIsbn.Length == 10)
            {
                result = await _soapClient.IsValidIsbn10Async(cleanIsbn);
            }
            else if (cleanIsbn.Length == 13)
            {
                result = await _soapClient.IsValidIsbn13Async(cleanIsbn);
            }
            else
            {
                _logger.LogWarning("Invalid ISBN length {Length} for ISBN {Isbn}", cleanIsbn.Length, isbn);
                return false;
            }

            _logger.LogDebug("SOAP service validation successful for ISBN {Isbn}: {Result}", isbn, result);
            return result;
        }
        catch (HttpRequestException ex)
        {
            _logger.LogWarning(ex,
                "SOAP service HTTP error for ISBN {Isbn}. Using fallback validation.",
                isbn);
            return ValidateIsbnChecksum(cleanIsbn);
        }
        catch (TaskCanceledException ex)
        {
            _logger.LogWarning(ex,
                "SOAP service timeout for ISBN {Isbn}. Using fallback validation.",
                isbn);
            return ValidateIsbnChecksum(cleanIsbn);
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex,
                "SOAP service validation failed for ISBN {Isbn}. Using fallback validation.",
                isbn);
            return ValidateIsbnChecksum(cleanIsbn);
        }
    }

    private bool IsValidIsbnFormat(string isbn)
    {
        return Regex.IsMatch(isbn, @"^\d{10}$") || Regex.IsMatch(isbn, @"^\d{13}$");
    }

    private bool ValidateIsbnChecksum(string isbn)
    {
        if (isbn.Length == 10)
        {
            return ValidateIsbn10Checksum(isbn);
        }
        else if (isbn.Length == 13)
        {
            return ValidateIsbn13Checksum(isbn);
        }

        return false;
    }

    private bool ValidateIsbn10Checksum(string isbn10)
    {
        try
        {
            int sum = 0;
            for (int i = 0; i < 9; i++)
            {
                sum += (isbn10[i] - '0') * (10 - i);
            }

            char lastChar = isbn10[9];
            int checkDigit = lastChar == 'X' ? 10 : (lastChar - '0');
            sum += checkDigit;

            return sum % 11 == 0;
        }
        catch
        {
            return false;
        }
    }

    private bool ValidateIsbn13Checksum(string isbn13)
    {
        try
        {
            int sum = 0;
            for (int i = 0; i < 12; i++)
            {
                int digit = isbn13[i] - '0';
                sum += (i % 2 == 0) ? digit : digit * 3;
            }

            int checkDigit = isbn13[12] - '0';
            int calculatedCheck = (10 - (sum % 10)) % 10;

            return checkDigit == calculatedCheck;
        }
        catch
        {
            return false;
        }
    }
}
