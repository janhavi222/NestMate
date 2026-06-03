using Microsoft.EntityFrameworkCore;
using NestMate.API.Data;
using NestMate.API.DTOs;

namespace NestMate.API.Services;

public class BudgetService : IBudgetService
{
    private readonly NestMateDbContext _context;

    public BudgetService(NestMateDbContext context)
    {
        _context = context;
    }

    public async Task<BudgetResponseDto> SetBudgetAsync(int userId, SetBudgetDto dto)
    {
        var user = await _context.Users.FindAsync(userId)
            ?? throw new KeyNotFoundException("User not found.");

        user.MonthlyBudget = dto.MonthlyBudget;
        await _context.SaveChangesAsync();

        return await GetBudgetStatusAsync(userId);
    }

    public async Task<BudgetResponseDto> GetBudgetStatusAsync(int userId)
    {
        var user = await _context.Users.FindAsync(userId)
            ?? throw new KeyNotFoundException("User not found.");

        // Calculate total spent this month from expense splits
        var now = DateTime.UtcNow;
        var totalSpent = await _context.ExpenseSplits
            .Where(es => es.UserId == userId
                && es.Expense.CreatedDate.Year == now.Year
                && es.Expense.CreatedDate.Month == now.Month)
            .SumAsync(es => es.ShareAmount);

        var remaining = user.MonthlyBudget - totalSpent;
        var percentage = user.MonthlyBudget > 0
            ? (double)(totalSpent / user.MonthlyBudget) * 100
            : 0;

        // Determine status based on spending percentage
        string status;
        if (percentage >= 100) status = "Over Budget";
        else if (percentage >= 80) status = "Warning";
        else status = "Safe";

        return new BudgetResponseDto
        {
            MonthlyBudget = user.MonthlyBudget,
            TotalSpentThisMonth = totalSpent,
            RemainingBudget = remaining,
            SpendingPercentage = Math.Round(percentage, 1),
            IsOverBudget = percentage >= 100,
            Status = status
        };
    }
}
