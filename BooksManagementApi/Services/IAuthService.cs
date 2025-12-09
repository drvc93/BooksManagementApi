using BooksManagementApi.DTOs;

namespace BooksManagementApi.Services;

public interface IAuthService
{
    Task<LoginResponseDto?> LoginAsync(LoginDto loginDto);
}
