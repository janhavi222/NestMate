using Microsoft.EntityFrameworkCore;
using NestMate.API.Data;
using NestMate.API.DTOs;
using NestMate.API.Helpers;
using NestMate.API.Models;

namespace NestMate.API.Services;

/// <summary>
/// Handles user registration and login.
/// 
/// REQUEST FLOW for Register:
/// 1. Controller receives RegisterDto from HTTP request
/// 2. Controller calls this service method
/// 3. Service validates data, hashes password, saves to DB
/// 4. Service generates JWT token and returns AuthResponseDto
/// 5. Controller returns the response to the client
/// </summary>
public class AuthService : IAuthService
{
    private readonly NestMateDbContext _context;
    private readonly JwtHelper _jwtHelper;

    public AuthService(NestMateDbContext context, JwtHelper jwtHelper)
    {
        _context = context;
        _jwtHelper = jwtHelper;
    }

    public async Task<AuthResponseDto> RegisterAsync(RegisterDto dto)
    {
        // Check if email already exists
        var existingUser = await _context.Users.FirstOrDefaultAsync(u => u.Email == dto.Email);
        if (existingUser != null)
            throw new InvalidOperationException("A user with this email already exists.");

        // Create new user with hashed password
        var user = new User
        {
            Name = dto.Name,
            Email = dto.Email,
            PasswordHash = BCrypt.Net.BCrypt.HashPassword(dto.Password),
            Role = "Member"
        };

        _context.Users.Add(user);
        await _context.SaveChangesAsync();

        // Generate JWT token
        var token = _jwtHelper.GenerateToken(user);

        return new AuthResponseDto
        {
            UserId = user.Id,
            Name = user.Name,
            Email = user.Email,
            Role = user.Role,
            Token = token
        };
    }

    public async Task<AuthResponseDto> LoginAsync(LoginDto dto)
    {
        // Find user by email
        var user = await _context.Users.FirstOrDefaultAsync(u => u.Email == dto.Email);
        if (user == null)
            throw new UnauthorizedAccessException("Invalid email or password.");

        // Verify password against stored hash
        if (!BCrypt.Net.BCrypt.Verify(dto.Password, user.PasswordHash))
            throw new UnauthorizedAccessException("Invalid email or password.");

        // Generate JWT token
        var token = _jwtHelper.GenerateToken(user);

        return new AuthResponseDto
        {
            UserId = user.Id,
            Name = user.Name,
            Email = user.Email,
            Role = user.Role,
            Token = token
        };
    }
}
