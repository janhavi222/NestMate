using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NestMate.API.DTOs;
using NestMate.API.Services;

namespace NestMate.API.Controllers;

[Authorize]
public class SettlementsController : BaseApiController
{
    private readonly ISettlementService _settlementService;

    public SettlementsController(ISettlementService settlementService)
    {
        _settlementService = settlementService;
    }

    /// <summary>
    /// Settle up - pay someone what you owe them.
    /// </summary>
    [HttpPost]
    public async Task<ActionResult<SettlementResponseDto>> SettleUp([FromBody] CreateSettlementDto dto)
    {
        var userId = GetUserId();
        var result = await _settlementService.SettleUpAsync(userId, dto);
        return Ok(result);
    }

    /// <summary>
    /// Get all settlements for a flat.
    /// </summary>
    [HttpGet("flat/{flatId}")]
    public async Task<ActionResult<List<SettlementResponseDto>>> GetFlatSettlements(int flatId)
    {
        var result = await _settlementService.GetFlatSettlementsAsync(flatId);
        return Ok(result);
    }

    /// <summary>
    /// Get balance summary - who owes whom.
    /// </summary>
    [HttpGet("balances/{flatId}")]
    public async Task<ActionResult<BalanceSummaryDto>> GetBalances(int flatId)
    {
        var result = await _settlementService.GetBalancesAsync(flatId);
        return Ok(result);
    }

    /// <summary>
    /// Get all flatmate profiles with spending and budget details.
    /// </summary>
    [HttpGet("profiles/{flatId}")]
    public async Task<ActionResult<List<FlatmateProfileDto>>> GetFlatmateProfiles(int flatId)
    {
        var result = await _settlementService.GetFlatmateProfilesAsync(flatId);
        return Ok(result);
    }

}
