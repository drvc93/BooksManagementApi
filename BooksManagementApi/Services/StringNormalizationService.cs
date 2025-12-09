using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;

namespace BooksManagementApi.Services;

public class StringNormalizationService : IStringNormalizationService
{
    public string Normalize(string input)
    {
        if (string.IsNullOrWhiteSpace(input))
            return string.Empty;

        // Convert to uppercase
        string normalized = input.ToUpper();

        // Remove numbers
        normalized = Regex.Replace(normalized, @"\d", "");

        // Replace special characters (accents) with their simple equivalents
        normalized = RemoveDiacritics(normalized);

        // Replace multiple consecutive spaces with a single space
        normalized = Regex.Replace(normalized, @"\s+", " ");

        // Trim leading and trailing spaces
        normalized = normalized.Trim();

        return normalized;
    }

    private string RemoveDiacritics(string text)
    {
        var normalizedString = text.Normalize(NormalizationForm.FormD);
        var stringBuilder = new StringBuilder();

        foreach (var c in normalizedString)
        {
            var unicodeCategory = CharUnicodeInfo.GetUnicodeCategory(c);
            if (unicodeCategory != UnicodeCategory.NonSpacingMark)
            {
                stringBuilder.Append(c);
            }
        }

        return stringBuilder.ToString().Normalize(NormalizationForm.FormC);
    }
}
