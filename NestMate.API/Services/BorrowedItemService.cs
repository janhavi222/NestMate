using Microsoft.EntityFrameworkCore;
using NestMate.API.Data;
using NestMate.API.DTOs;
using NestMate.API.Models;

namespace NestMate.API.Services;

public class BorrowedItemService : IBorrowedItemService
{
    private readonly NestMateDbContext _context;

    public BorrowedItemService(NestMateDbContext context)
    {
        _context = context;
    }

    public async Task<BorrowedItemResponseDto> AddBorrowedItemAsync(int ownerId, CreateBorrowedItemDto dto)
    {
        var owner = await _context.Users.FindAsync(ownerId)
            ?? throw new KeyNotFoundException("Owner not found.");

        var borrower = await _context.Users.FindAsync(dto.BorrowedById)
            ?? throw new KeyNotFoundException("Borrower not found.");

        if (ownerId == dto.BorrowedById)
            throw new InvalidOperationException("You cannot lend an item to yourself.");

        var item = new BorrowedItem
        {
            ItemName = dto.ItemName,
            OwnerId = ownerId,
            BorrowedById = dto.BorrowedById,
            BorrowDate = DateTime.UtcNow,
            IsReturned = false,
            ReminderDate = dto.ReminderDate
        };

        _context.BorrowedItems.Add(item);
        await _context.SaveChangesAsync();

        return MapToDto(item, owner.Name, borrower.Name);
    }

    public async Task<BorrowedItemResponseDto> MarkAsReturnedAsync(int userId, int itemId)
    {
        var item = await _context.BorrowedItems
            .Include(b => b.Owner)
            .Include(b => b.BorrowedBy)
            .FirstOrDefaultAsync(b => b.Id == itemId && (b.OwnerId == userId || b.BorrowedById == userId))
            ?? throw new KeyNotFoundException("Item not found or you don't have permission.");

        item.IsReturned = true;
        item.ReturnDate = DateTime.UtcNow;
        await _context.SaveChangesAsync();

        return MapToDto(item, item.Owner.Name, item.BorrowedBy.Name);
    }

    public async Task<List<BorrowedItemResponseDto>> GetMyLentItemsAsync(int userId)
    {
        var items = await _context.BorrowedItems
            .Include(b => b.Owner)
            .Include(b => b.BorrowedBy)
            .Where(b => b.OwnerId == userId)
            .OrderByDescending(b => b.BorrowDate)
            .ToListAsync();

        return items.Select(i => MapToDto(i, i.Owner.Name, i.BorrowedBy.Name)).ToList();
    }

    public async Task<List<BorrowedItemResponseDto>> GetMyBorrowedItemsAsync(int userId)
    {
        var items = await _context.BorrowedItems
            .Include(b => b.Owner)
            .Include(b => b.BorrowedBy)
            .Where(b => b.BorrowedById == userId)
            .OrderByDescending(b => b.BorrowDate)
            .ToListAsync();

        return items.Select(i => MapToDto(i, i.Owner.Name, i.BorrowedBy.Name)).ToList();
    }

    private static BorrowedItemResponseDto MapToDto(BorrowedItem item, string ownerName, string borrowerName)
    {
        return new BorrowedItemResponseDto
        {
            Id = item.Id,
            ItemName = item.ItemName,
            OwnerName = ownerName,
            OwnerId = item.OwnerId,
            BorrowedByName = borrowerName,
            BorrowedById = item.BorrowedById,
            BorrowDate = item.BorrowDate,
            ReturnDate = item.ReturnDate,
            IsReturned = item.IsReturned,
            ReminderDate = item.ReminderDate
        };
    }
}
