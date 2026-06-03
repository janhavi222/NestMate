using Microsoft.AspNetCore.Mvc;
using NestMate.API.DTOs;
using NestMate.API.Services;

namespace NestMate.API.Controllers;

/// <summary>
/// Handles user registration and login.
/// This is a PUBLIC controller - no [Authorize] attribute needed.
/// </summary>
[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly IAuthService _authService;

    // Dependency Injection: ASP.NET Core automatically provides the IAuthService implementation
    public AuthController(IAuthService authService)
    {
        _authService = authService;
    }

    /// <summary>
    /// Register a new user account.
    /// </summary>
    [HttpPost("register")]
    public async Task<ActionResult<AuthResponseDto>> Register([FromBody] RegisterDto dto)
    {
        var result = await _authService.RegisterAsync(dto);
        return Ok(result);
    }

    /// <summary>
    /// Login with email and password to get a JWT token.
    /// </summary>
    [HttpPost("login")]
    public async Task<ActionResult<AuthResponseDto>> Login([FromBody] LoginDto dto)
    {
        var result = await _authService.LoginAsync(dto);
        return Ok(result);
    }
}
