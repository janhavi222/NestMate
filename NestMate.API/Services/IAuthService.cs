using NestMate.API.DTOs;

namespace NestMate.API.Services;

/// <summary>
/// Defines the contract for authentication operations.
/// Using an interface allows us to swap implementations (e.g., for testing).
/// </summary>
public interface IAuthService
{
    Task<AuthResponseDto> RegisterAsync(RegisterDto dto);
    Task<AuthResponseDto> LoginAsync(LoginDto dto);
}
