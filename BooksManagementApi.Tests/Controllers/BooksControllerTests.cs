using BooksManagementApi.Controllers;
using BooksManagementApi.DTOs;
using BooksManagementApi.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Moq;
using Xunit;

namespace BooksManagementApi.Tests.Controllers;

public class BooksControllerTests
{
    private readonly Mock<IBookService> _serviceMock;
    private readonly Mock<ILogger<BooksController>> _loggerMock;
    private readonly BooksController _controller;

    public BooksControllerTests()
    {
        _serviceMock = new Mock<IBookService>();
        _loggerMock = new Mock<ILogger<BooksController>>();
        _controller = new BooksController(_serviceMock.Object, _loggerMock.Object);
    }

    [Fact]
    public async Task GetById_ShouldReturnOk_WhenBookExists()
    {
        // Arrange
        var bookId = Guid.NewGuid();
        var bookDto = new BookDto
        {
            Id = bookId,
            Title = "TEST BOOK",
            Isbn = "1234567890",
            PublicationYear = 2020,
            AuthorId = Guid.NewGuid(),
            AuthorName = "TEST AUTHOR"
        };

        _serviceMock.Setup(x => x.GetByIdAsync(bookId))
            .ReturnsAsync(bookDto);

        // Act
        var result = await _controller.GetById(bookId);

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(result.Result);
        var returnedBook = Assert.IsType<BookDto>(okResult.Value);
        Assert.Equal(bookId, returnedBook.Id);
    }

    [Fact]
    public async Task GetById_ShouldReturnNotFound_WhenBookDoesNotExist()
    {
        // Arrange
        var bookId = Guid.NewGuid();
        _serviceMock.Setup(x => x.GetByIdAsync(bookId))
            .ReturnsAsync((BookDto?)null);

        // Act
        var result = await _controller.GetById(bookId);

        // Assert
        Assert.IsType<NotFoundObjectResult>(result.Result);
    }

    [Fact]
    public async Task Create_ShouldReturnCreatedAtAction_WhenSuccessful()
    {
        // Arrange
        var createDto = new CreateBookDto
        {
            Isbn = "1234567890",
            Title = "Test Book",
            PublicationYear = 2020,
            AuthorId = Guid.NewGuid()
        };

        var createdBook = new BookDto
        {
            Id = Guid.NewGuid(),
            Isbn = createDto.Isbn,
            Title = "TEST BOOK",
            PublicationYear = createDto.PublicationYear,
            AuthorId = createDto.AuthorId,
            AuthorName = "TEST AUTHOR"
        };

        _serviceMock.Setup(x => x.CreateAsync(createDto))
            .ReturnsAsync(createdBook);

        // Act
        var result = await _controller.Create(createDto);

        // Assert
        var createdResult = Assert.IsType<CreatedAtActionResult>(result.Result);
        var returnedBook = Assert.IsType<BookDto>(createdResult.Value);
        Assert.Equal(createdBook.Id, returnedBook.Id);
    }

    [Fact]
    public async Task Create_ShouldReturnBadRequest_WhenInvalidOperationExceptionThrown()
    {
        // Arrange
        var createDto = new CreateBookDto
        {
            Isbn = "invalid",
            Title = "Test Book",
            PublicationYear = 2020,
            AuthorId = Guid.NewGuid()
        };

        _serviceMock.Setup(x => x.CreateAsync(createDto))
            .ThrowsAsync(new InvalidOperationException("Invalid ISBN"));

        // Act
        var result = await _controller.Create(createDto);

        // Assert
        Assert.IsType<BadRequestObjectResult>(result.Result);
    }

    [Fact]
    public async Task Delete_ShouldReturnNoContent_WhenSuccessful()
    {
        // Arrange
        var bookId = Guid.NewGuid();
        _serviceMock.Setup(x => x.DeleteAsync(bookId))
            .ReturnsAsync(true);

        // Act
        var result = await _controller.Delete(bookId);

        // Assert
        Assert.IsType<NoContentResult>(result);
    }

    [Fact]
    public async Task Delete_ShouldReturnNotFound_WhenBookDoesNotExist()
    {
        // Arrange
        var bookId = Guid.NewGuid();
        _serviceMock.Setup(x => x.DeleteAsync(bookId))
            .ReturnsAsync(false);

        // Act
        var result = await _controller.Delete(bookId);

        // Assert
        Assert.IsType<NotFoundObjectResult>(result);
    }

    [Fact]
    public async Task ValidateIsbn_ShouldReturnOk_WithValidationResult()
    {
        // Arrange
        var isbn = "1234567890";
        _serviceMock.Setup(x => x.ValidateIsbnAsync(isbn))
            .ReturnsAsync(true);

        // Act
        var result = await _controller.ValidateIsbn(isbn);

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(result.Result);
        Assert.NotNull(okResult.Value);
    }
}
