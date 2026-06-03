using NestMate.API.DTOs;

namespace NestMate.API.Services;

public interface IBorrowedItemService
{
    Task<BorrowedItemResponseDto> AddBorrowedItemAsync(int ownerId, CreateBorrowedItemDto dto);
    Task<BorrowedItemResponseDto> MarkAsReturnedAsync(int userId, int itemId);
    Task<List<BorrowedItemResponseDto>> GetMyLentItemsAsync(int userId);
    Task<List<BorrowedItemResponseDto>> GetMyBorrowedItemsAsync(int userId);
}
