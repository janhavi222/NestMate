using System.ComponentModel.DataAnnotations;

namespace NestMate.API.DTOs;

// ===== BUDGET DTOs =====

public class SetBudgetDto
{
    [Required, Range(1, double.MaxValue, ErrorMessage = "Budget must be greater than 0")]
    public decimal MonthlyBudget { get; set; }
}

public class BudgetResponseDto
{
    public decimal MonthlyBudget { get; set; }
    public decimal TotalSpentThisMonth { get; set; }
    public decimal RemainingBudget { get; set; }
    public double SpendingPercentage { get; set; }
    public bool IsOverBudget { get; set; }
    public string Status { get; set; } = string.Empty; // "Safe", "Warning", "Over Budget"
}
