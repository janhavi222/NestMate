using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NestMate.API.DTOs;
using NestMate.API.Services;

namespace NestMate.API.Controllers;

/// <summary>
/// Manages flat/group operations.
/// All endpoints require authentication (JWT token).
/// </summary>
[Authorize]
public class FlatsController : BaseApiController
{
    private readonly IFlatService _flatService;

    public FlatsController(IFlatService flatService)
    {
        _flatService = flatService;
    }

    /// <summary>
    /// Create a new flat. The creator becomes Admin.
    /// </summary>
    [HttpPost]
    public async Task<ActionResult<FlatResponseDto>> CreateFlat([FromBody] CreateFlatDto dto)
    {
        var userId = GetUserId();
        var result = await _flatService.CreateFlatAsync(userId, dto);
        return CreatedAtAction(nameof(GetMyFlat), result);
    }

    /// <summary>
    /// Join an existing flat using a join code.
    /// </summary>
    [HttpPost("join")]
    public async Task<ActionResult<FlatResponseDto>> JoinFlat([FromBody] JoinFlatDto dto)
    {
        var userId = GetUserId();
        var result = await _flatService.JoinFlatAsync(userId, dto);
        return Ok(result);
    }

    /// <summary>
    /// Get details of your current flat.
    /// </summary>
    [HttpGet("my-flat")]
    public async Task<ActionResult<FlatResponseDto>> GetMyFlat()
    {
        var userId = GetUserId();
        var result = await _flatService.GetMyFlatAsync(userId);
        return Ok(result);
    }

    /// <summary>
    /// Get flat details by ID (Admin only).
    /// </summary>
    [HttpGet("{flatId}")]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<FlatResponseDto>> GetFlatById(int flatId)
    {
        var result = await _flatService.GetFlatDetailsAsync(flatId);
        return Ok(result);
    }

    /// <summary>
    /// Promote a flatmate to Admin (Admin only).
    /// </summary>
    [HttpPut("members/{userId}/make-admin")]
    public async Task<ActionResult<FlatResponseDto>> MakeAdmin(int userId)
    {
        var requesterId = GetUserId();
        var result = await _flatService.MakeAdminAsync(requesterId, userId);
        return Ok(result);
    }

    /// <summary>
    /// Remove a member from the flat (Admin only).
    /// </summary>
    [HttpDelete("members/{userId}")]
    public async Task<ActionResult<FlatResponseDto>> RemoveMember(int userId)
    {
        var requesterId = GetUserId();
        var result = await _flatService.RemoveMemberAsync(requesterId, userId);
        return Ok(result);
    }

    /// <summary>
    /// Rename the flat/group (Admin only).
    /// </summary>
    [HttpPut]
    public async Task<ActionResult<FlatResponseDto>> UpdateFlat([FromBody] UpdateFlatDto dto)
    {
        var requesterId = GetUserId();
        var result = await _flatService.UpdateFlatNameAsync(requesterId, dto);
        return Ok(result);
    }

}
