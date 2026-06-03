using System.ComponentModel.DataAnnotations;

namespace NestMate.API.DTOs;

// ===== EXPENSE DTOs =====

public class CreateExpenseDto
{
    [Required, Range(0.01, double.MaxValue, ErrorMessage = "Amount must be greater than 0")]
    public decimal Amount { get; set; }

    [Required, MaxLength(50)]
    public string Category { get; set; } = string.Empty;

    [MaxLength(250)]
    public string Description { get; set; } = string.Empty;

    /// <summary>
    /// "Equal" = split equally among all flat members.
    /// "Custom" = use the CustomSplits list to specify amounts.
    /// "Selected" = split equally among SelectedUserIds only.
    /// </summary>
    [Required]
    public string SplitType { get; set; } = "Equal";

    /// <summary>
    /// Only required when SplitType is "Custom".
    /// Each entry specifies a user and their share amount.
    /// </summary>
    public List<CustomSplitDto>? CustomSplits { get; set; }

    /// <summary>
    /// Only required when SplitType is "Selected".
    /// List of user IDs to split equally among.
    /// </summary>
    public List<int>? SelectedUserIds { get; set; }
}

public class CustomSplitDto
{
    public int UserId { get; set; }
    public decimal Amount { get; set; }
}

public class ExpenseResponseDto
{
    public int Id { get; set; }
    public decimal Amount { get; set; }
    public string Category { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public DateTime CreatedDate { get; set; }
    public DateTime? ModifiedDate { get; set; }
    public string? ModifiedByUserName { get; set; }
    public string PaidByUserName { get; set; } = string.Empty;
    public int PaidByUserId { get; set; }
    public List<ExpenseSplitResponseDto> Splits { get; set; } = new();
    public List<ExpenseHistoryDto> History { get; set; } = new();
}

public class ExpenseSplitResponseDto
{
    public int UserId { get; set; }
    public string UserName { get; set; } = string.Empty;
    public decimal ShareAmount { get; set; }
}

public class ExpenseHistoryDto
{
    public decimal PreviousAmount { get; set; }
    public string PreviousCategory { get; set; } = string.Empty;
    public string PreviousDescription { get; set; } = string.Empty;
    public string Action { get; set; } = string.Empty;
    public string ChangesDescription { get; set; } = string.Empty;
    public string ModifiedByUserName { get; set; } = string.Empty;
    public DateTime ModifiedDate { get; set; }
}

public class UpdateExpenseDto
{
    [Range(0.01, double.MaxValue, ErrorMessage = "Amount must be greater than 0")]
    public decimal? Amount { get; set; }

    [MaxLength(50)]
    public string? Category { get; set; }

    [MaxLength(250)]
    public string? Description { get; set; }

    public string? SplitType { get; set; }
    public List<CustomSplitDto>? CustomSplits { get; set; }
    public List<int>? SelectedUserIds { get; set; }
}

public class MonthlyExpenseDto
{
    public int Month { get; set; }
    public int Year { get; set; }
    public decimal TotalAmount { get; set; }
    public List<ExpenseResponseDto> Expenses { get; set; } = new();
}
