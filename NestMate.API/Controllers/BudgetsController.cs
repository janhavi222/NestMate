using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NestMate.API.DTOs;
using NestMate.API.Services;

namespace NestMate.API.Controllers;

[Authorize]
public class BudgetsController : BaseApiController
{
    private readonly IBudgetService _budgetService;

    public BudgetsController(IBudgetService budgetService)
    {
        _budgetService = budgetService;
    }

    /// <summary>
    /// Set or update your monthly budget.
    /// </summary>
    [HttpPost]
    public async Task<ActionResult<BudgetResponseDto>> SetBudget([FromBody] SetBudgetDto dto)
    {
        var userId = GetUserId();
        var result = await _budgetService.SetBudgetAsync(userId, dto);
        return Ok(result);
    }

    /// <summary>
    /// Get your current budget status with spending analytics.
    /// </summary>
    [HttpGet("status")]
    public async Task<ActionResult<BudgetResponseDto>> GetBudgetStatus()
    {
        var userId = GetUserId();
        var result = await _budgetService.GetBudgetStatusAsync(userId);
        return Ok(result);
    }

}
