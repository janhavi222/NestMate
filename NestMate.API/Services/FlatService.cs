using Microsoft.EntityFrameworkCore;
using NestMate.API.Data;
using NestMate.API.DTOs;
using NestMate.API.Models;

namespace NestMate.API.Services;

public class FlatService : IFlatService
{
    private readonly NestMateDbContext _context;

    public FlatService(NestMateDbContext context)
    {
        _context = context;
    }

    public async Task<FlatResponseDto> CreateFlatAsync(int userId, CreateFlatDto dto)
    {
        var user = await _context.Users.FindAsync(userId)
            ?? throw new KeyNotFoundException("User not found.");

        if (user.FlatId != null)
            throw new InvalidOperationException("You already belong to a flat. Leave it first.");

        // Generate a unique 6-character join code
        var flat = new Flat
        {
            FlatName = dto.FlatName,
            JoinCode = Guid.NewGuid().ToString()[..6].ToUpper(),
            CreatedDate = DateTime.UtcNow
        };

        _context.Flats.Add(flat);
        await _context.SaveChangesAsync();

        // Make the creator an Admin of this flat
        user.FlatId = flat.Id;
        user.Role = "Admin";
        await _context.SaveChangesAsync();

        return await GetFlatDetailsAsync(flat.Id);
    }

    public async Task<FlatResponseDto> JoinFlatAsync(int userId, JoinFlatDto dto)
    {
        var user = await _context.Users.FindAsync(userId)
            ?? throw new KeyNotFoundException("User not found.");

        if (user.FlatId != null)
            throw new InvalidOperationException("You already belong to a flat.");

        var flat = await _context.Flats.FirstOrDefaultAsync(f => f.JoinCode == dto.JoinCode)
            ?? throw new KeyNotFoundException("Invalid join code. No flat found.");

        user.FlatId = flat.Id;
        await _context.SaveChangesAsync();

        return await GetFlatDetailsAsync(flat.Id);
    }

    public async Task<FlatResponseDto> GetFlatDetailsAsync(int flatId)
    {
        var flat = await _context.Flats
            .Include(f => f.Members)
            .FirstOrDefaultAsync(f => f.Id == flatId)
            ?? throw new KeyNotFoundException("Flat not found.");

        return MapToDto(flat);
    }

    public async Task<FlatResponseDto> GetMyFlatAsync(int userId)
    {
        var user = await _context.Users.FindAsync(userId)
            ?? throw new KeyNotFoundException("User not found.");

        if (user.FlatId == null)
            throw new InvalidOperationException("You don't belong to any flat yet.");

        return await GetFlatDetailsAsync(user.FlatId.Value);
    }

    public async Task<FlatResponseDto> MakeAdminAsync(int requesterId, int targetUserId)
    {
        var (requester, target) = await GetFlatPairAsync(requesterId, targetUserId);

        target.Role = "Admin";
        await _context.SaveChangesAsync();

        return await GetFlatDetailsAsync(requester.FlatId!.Value);
    }

    public async Task<FlatResponseDto> RemoveMemberAsync(int requesterId, int targetUserId)
    {
        var (requester, target) = await GetFlatPairAsync(requesterId, targetUserId);

        if (requester.Id == target.Id)
            throw new InvalidOperationException("You can't remove yourself from the flat.");

        var flatId = requester.FlatId!.Value;

        target.FlatId = null;
        target.Role = "Member";
        await _context.SaveChangesAsync();

        return await GetFlatDetailsAsync(flatId);
    }

    public async Task<FlatResponseDto> UpdateFlatNameAsync(int requesterId, UpdateFlatDto dto)
    {
        var requester = await _context.Users.FindAsync(requesterId)
            ?? throw new KeyNotFoundException("User not found.");

        if (requester.FlatId == null)
            throw new InvalidOperationException("You don't belong to any flat.");

        if (requester.Role != "Admin")
            throw new UnauthorizedAccessException("Only an admin can rename the flat.");

        var flat = await _context.Flats.FindAsync(requester.FlatId.Value)
            ?? throw new KeyNotFoundException("Flat not found.");

        flat.FlatName = dto.FlatName.Trim();
        await _context.SaveChangesAsync();

        return await GetFlatDetailsAsync(flat.Id);
    }

    /// <summary>
    /// Validates that the requester is an Admin and that the target belongs to the same flat.
    /// </summary>
    private async Task<(User requester, User target)> GetFlatPairAsync(int requesterId, int targetUserId)
    {
        var requester = await _context.Users.FindAsync(requesterId)
            ?? throw new KeyNotFoundException("User not found.");

        if (requester.FlatId == null)
            throw new InvalidOperationException("You don't belong to any flat.");

        if (requester.Role != "Admin")
            throw new UnauthorizedAccessException("Only an admin can manage flat members.");

        var target = await _context.Users.FindAsync(targetUserId)
            ?? throw new KeyNotFoundException("Member not found.");

        if (target.FlatId != requester.FlatId)
            throw new InvalidOperationException("That member is not part of your flat.");

        return (requester, target);
    }

    private static FlatResponseDto MapToDto(Flat flat)
    {
        return new FlatResponseDto
        {
            Id = flat.Id,
            FlatName = flat.FlatName,
            JoinCode = flat.JoinCode,
            CreatedDate = flat.CreatedDate,
            Members = flat.Members.Select(m => new FlatMemberDto
            {
                Id = m.Id,
                Name = m.Name,
                Email = m.Email,
                Role = m.Role
            }).ToList()
        };
    }
}
