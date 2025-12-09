using BooksManagementApi.DTOs;
using BooksManagementApi.Models;
using BooksManagementApi.Repositories;
using BooksManagementApi.Services;
using Microsoft.Extensions.Logging;
using Moq;
using Xunit;

namespace BooksManagementApi.Tests.Services;

public class AuthorServiceTests
{
    private readonly Mock<IAuthorRepository> _repositoryMock;
    private readonly Mock<IStringNormalizationService> _normalizationMock;
    private readonly Mock<ILogger<AuthorService>> _loggerMock;
    private readonly AuthorService _service;

    public AuthorServiceTests()
    {
        _repositoryMock = new Mock<IAuthorRepository>();
        _normalizationMock = new Mock<IStringNormalizationService>();
        _loggerMock = new Mock<ILogger<AuthorService>>();

        _service = new AuthorService(
            _repositoryMock.Object,
            _normalizationMock.Object,
            _loggerMock.Object);
    }

    [Fact]
    public async Task CreateAsync_ShouldNormalizeName_AndCreateAuthor()
    {
        // Arrange
        var createDto = new CreateAuthorDto
        {
            Name = "García Márquez",
            BirthDate = new DateTime(1927, 3, 6)
        };

        var normalizedName = "GARCIA MARQUEZ";
        _normalizationMock.Setup(x => x.Normalize(createDto.Name))
            .Returns(normalizedName);

        var createdAuthor = new Author
        {
            Id = Guid.NewGuid(),
            Name = normalizedName,
            BirthDate = createDto.BirthDate
        };

        _repositoryMock.Setup(x => x.CreateAsync(It.IsAny<Author>()))
            .ReturnsAsync(createdAuthor);

        // Act
        var result = await _service.CreateAsync(createDto);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(normalizedName, result.Name);
        Assert.Equal(createDto.BirthDate, result.BirthDate);
        _normalizationMock.Verify(x => x.Normalize(createDto.Name), Times.Once);
        _repositoryMock.Verify(x => x.CreateAsync(It.Is<Author>(a => a.Name == normalizedName)), Times.Once);
    }

    [Fact]
    public async Task GetByIdAsync_ShouldReturnAuthor_WhenExists()
    {
        // Arrange
        var authorId = Guid.NewGuid();
        var author = new Author
        {
            Id = authorId,
            Name = "GABRIEL GARCIA MARQUEZ",
            BirthDate = new DateTime(1927, 3, 6)
        };

        _repositoryMock.Setup(x => x.GetByIdAsync(authorId))
            .ReturnsAsync(author);

        // Act
        var result = await _service.GetByIdAsync(authorId);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(authorId, result.Id);
        Assert.Equal(author.Name, result.Name);
    }

    [Fact]
    public async Task GetByIdAsync_ShouldReturnNull_WhenNotExists()
    {
        // Arrange
        var authorId = Guid.NewGuid();
        _repositoryMock.Setup(x => x.GetByIdAsync(authorId))
            .ReturnsAsync((Author?)null);

        // Act
        var result = await _service.GetByIdAsync(authorId);

        // Assert
        Assert.Null(result);
    }

    [Fact]
    public async Task UpdateAsync_ShouldNormalizeName_WhenNameProvided()
    {
        // Arrange
        var authorId = Guid.NewGuid();
        var existingAuthor = new Author
        {
            Id = authorId,
            Name = "OLD NAME",
            BirthDate = new DateTime(1927, 3, 6)
        };

        var updateDto = new UpdateAuthorDto
        {
            Name = "New Name"
        };

        var normalizedName = "NEW NAME";
        _normalizationMock.Setup(x => x.Normalize(updateDto.Name!))
            .Returns(normalizedName);

        _repositoryMock.Setup(x => x.GetByIdAsync(authorId))
            .ReturnsAsync(existingAuthor);

        _repositoryMock.Setup(x => x.UpdateAsync(It.IsAny<Author>()))
            .ReturnsAsync(existingAuthor);

        // Act
        var result = await _service.UpdateAsync(authorId, updateDto);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(normalizedName, existingAuthor.Name);
        _normalizationMock.Verify(x => x.Normalize(updateDto.Name!), Times.Once);
    }

    [Fact]
    public async Task DeleteAsync_ShouldReturnTrue_WhenAuthorDeleted()
    {
        // Arrange
        var authorId = Guid.NewGuid();
        _repositoryMock.Setup(x => x.DeleteAsync(authorId))
            .ReturnsAsync(true);

        // Act
        var result = await _service.DeleteAsync(authorId);

        // Assert
        Assert.True(result);
        _repositoryMock.Verify(x => x.DeleteAsync(authorId), Times.Once);
    }
}
