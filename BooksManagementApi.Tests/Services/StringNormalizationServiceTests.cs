using BooksManagementApi.Services;
using Xunit;

namespace BooksManagementApi.Tests.Services;

public class StringNormalizationServiceTests
{
    private readonly StringNormalizationService _service;

    public StringNormalizationServiceTests()
    {
        _service = new StringNormalizationService();
    }

    [Fact]
    public void Normalize_ShouldConvertToUpperCase()
    {
        // Arrange
        var input = "test string";

        // Act
        var result = _service.Normalize(input);

        // Assert
        Assert.Equal("TEST STRING", result);
    }

    [Fact]
    public void Normalize_ShouldRemoveNumbers()
    {
        // Arrange
        var input = "Test123String456";

        // Act
        var result = _service.Normalize(input);

        // Assert
        Assert.Equal("TESTSTRING", result);
    }

    [Fact]
    public void Normalize_ShouldRemoveDiacritics()
    {
        // Arrange
        var input = "Ángel José Ñoño";

        // Act
        var result = _service.Normalize(input);

        // Assert
        Assert.Equal("ANGEL JOSE NONO", result);
    }

    [Fact]
    public void Normalize_ShouldReplaceMultipleSpacesWithSingleSpace()
    {
        // Arrange
        var input = "Test   Multiple    Spaces";

        // Act
        var result = _service.Normalize(input);

        // Assert
        Assert.Equal("TEST MULTIPLE SPACES", result);
    }

    [Fact]
    public void Normalize_ShouldHandleEmptyString()
    {
        // Arrange
        var input = "";

        // Act
        var result = _service.Normalize(input);

        // Assert
        Assert.Equal("", result);
    }

    [Fact]
    public void Normalize_ShouldHandleComplexString()
    {
        // Arrange
        var input = "García Márquez  123  Año 2024";

        // Act
        var result = _service.Normalize(input);

        // Assert
        Assert.Equal("GARCIA MARQUEZ ANO", result);
    }
}
