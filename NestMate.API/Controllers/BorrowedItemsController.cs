using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NestMate.API.DTOs;
using NestMate.API.Services;

namespace NestMate.API.Controllers;

[Authorize]
public class BorrowedItemsController : BaseApiController
{
    private readonly IBorrowedItemService _borrowedItemService;

    public BorrowedItemsController(IBorrowedItemService borrowedItemService)
    {
        _borrowedItemService = borrowedItemService;
    }

    /// <summary>
    /// Add a new borrowed item (you are the owner lending it out).
    /// </summary>
    [HttpPost]
    public async Task<ActionResult<BorrowedItemResponseDto>> AddBorrowedItem([FromBody] CreateBorrowedItemDto dto)
    {
        var userId = GetUserId();
        var result = await _borrowedItemService.AddBorrowedItemAsync(userId, dto);
        return CreatedAtAction(nameof(GetMyLentItems), result);
    }

    /// <summary>
    /// Mark an item as returned.
    /// </summary>
    [HttpPut("{itemId}/return")]
    public async Task<ActionResult<BorrowedItemResponseDto>> MarkAsReturned(int itemId)
    {
        var userId = GetUserId();
        var result = await _borrowedItemService.MarkAsReturnedAsync(userId, itemId);
        return Ok(result);
    }

    /// <summary>
    /// Get items you have lent to others.
    /// </summary>
    [HttpGet("lent")]
    public async Task<ActionResult<List<BorrowedItemResponseDto>>> GetMyLentItems()
    {
        var userId = GetUserId();
        var result = await _borrowedItemService.GetMyLentItemsAsync(userId);
        return Ok(result);
    }

    /// <summary>
    /// Get items you have borrowed from others.
    /// </summary>
    [HttpGet("borrowed")]
    public async Task<ActionResult<List<BorrowedItemResponseDto>>> GetMyBorrowedItems()
    {
        var userId = GetUserId();
        var result = await _borrowedItemService.GetMyBorrowedItemsAsync(userId);
        return Ok(result);
    }

}
