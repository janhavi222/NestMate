using System.ComponentModel.DataAnnotations;

namespace NestMate.API.DTOs;

// ===== SETTLEMENT DTOs =====

public class CreateSettlementDto
{
    [Required]
    public int PaidToUserId { get; set; }

    [Required, Range(0.01, double.MaxValue)]
    public decimal Amount { get; set; }

    [MaxLength(200)]
    public string Note { get; set; } = string.Empty;
}

public class SettlementResponseDto
{
    public int Id { get; set; }
    public int PaidByUserId { get; set; }
    public string PaidByUserName { get; set; } = string.Empty;
    public int PaidToUserId { get; set; }
    public string PaidToUserName { get; set; } = string.Empty;
    public decimal Amount { get; set; }
    public string Note { get; set; } = string.Empty;
    public DateTime CreatedDate { get; set; }
}

public class BalanceDto
{
    public int UserId { get; set; }
    public string UserName { get; set; } = string.Empty;
    public decimal NetBalance { get; set; } // positive = is owed, negative = owes
}

public class BalanceSummaryDto
{
    public List<BalanceDto> Balances { get; set; } = new();
    public List<OwesDto> Simplification { get; set; } = new();
}

public class OwesDto
{
    public int FromUserId { get; set; }
    public string FromUserName { get; set; } = string.Empty;
    public int ToUserId { get; set; }
    public string ToUserName { get; set; } = string.Empty;
    public decimal Amount { get; set; }
}

public class FlatmateProfileDto
{
    public int UserId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Role { get; set; } = string.Empty;
    public decimal TotalPaid { get; set; }
    public decimal TotalOwed { get; set; }
    public decimal NetBalance { get; set; }
    public decimal MonthlyBudget { get; set; }
    public decimal SpentThisMonth { get; set; }
    public double BudgetPercentage { get; set; }
    public List<CategorySpendingDto> SpendingByCategory { get; set; } = new();
}

public class CategorySpendingDto
{
    public string Category { get; set; } = string.Empty;
    public decimal Amount { get; set; }
}
