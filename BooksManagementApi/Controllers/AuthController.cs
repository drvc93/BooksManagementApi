using Microsoft.AspNetCore.Mvc;
using BooksManagementApi.DTOs;
using BooksManagementApi.Services;

namespace BooksManagementApi.Controllers;

[ApiController]
[Route("[controller]")]
public class AuthController : ControllerBase
{
    private readonly IAuthService _authService;
    private readonly ILogger<AuthController> _logger;

    public AuthController(IAuthService authService, ILogger<AuthController> logger)
    {
        _authService = authService;
        _logger = logger;
    }

    [HttpGet("login")]
    public async Task<ActionResult<LoginResponseDto>> Login([FromQuery] string username, [FromQuery] string password)
    {
        var loginDto = new LoginDto
        {
            Username = username,
            Password = password
        };

        var result = await _authService.LoginAsync(loginDto);

        if (result == null)
        {
            return Unauthorized(new ProblemDetails
            {
                Status = 401,
                Title = "Unauthorized",
                Detail = "Invalid username or password"
            });
        }

        return Ok(result);
    }
}
