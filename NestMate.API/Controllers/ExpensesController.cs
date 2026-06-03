using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NestMate.API.DTOs;
using NestMate.API.Services;

namespace NestMate.API.Controllers;

[Authorize]
public class ExpensesController : BaseApiController
{
    private readonly IExpenseService _expenseService;

    public ExpensesController(IExpenseService expenseService)
    {
        _expenseService = expenseService;
    }

    /// <summary>
    /// Add a new expense and split it among flatmates.
    /// </summary>
    [HttpPost]
    public async Task<ActionResult<ExpenseResponseDto>> AddExpense([FromBody] CreateExpenseDto dto)
    {
        var userId = GetUserId();
        var result = await _expenseService.AddExpenseAsync(userId, dto);
        return CreatedAtAction(nameof(GetFlatExpenses), new { flatId = 0 }, result);
    }

    /// <summary>
    /// Get all expenses for a flat.
    /// </summary>
    [HttpGet("flat/{flatId}")]
    public async Task<ActionResult<List<ExpenseResponseDto>>> GetFlatExpenses(int flatId)
    {
        var result = await _expenseService.GetFlatExpensesAsync(flatId);
        return Ok(result);
    }

    /// <summary>
    /// Get monthly expense history for a flat.
    /// </summary>
    [HttpGet("flat/{flatId}/monthly")]
    public async Task<ActionResult<MonthlyExpenseDto>> GetMonthlyExpenses(
        int flatId, [FromQuery] int year, [FromQuery] int month)
    {
        var result = await _expenseService.GetMonthlyExpensesAsync(flatId, year, month);
        return Ok(result);
    }

    /// <summary>
    /// Update an existing expense.
    /// </summary>
    [HttpPut("{expenseId}")]
    public async Task<ActionResult<ExpenseResponseDto>> UpdateExpense(int expenseId, [FromBody] UpdateExpenseDto dto)
    {
        var userId = GetUserId();
        var result = await _expenseService.UpdateExpenseAsync(userId, expenseId, dto);
        return Ok(result);
    }

    /// <summary>
    /// Delete an expense.
    /// </summary>
    [HttpDelete("{expenseId}")]
    public async Task<ActionResult> DeleteExpense(int expenseId)
    {
        var userId = GetUserId();
        await _expenseService.DeleteExpenseAsync(userId, expenseId);
        return NoContent();
    }

    /// <summary>
    /// Get the edit history of an expense.
    /// </summary>
    [HttpGet("{expenseId}/history")]
    public async Task<ActionResult<List<ExpenseHistoryDto>>> GetExpenseHistory(int expenseId)
    {
        var result = await _expenseService.GetExpenseHistoryAsync(expenseId);
        return Ok(result);
    }

}
