using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace NestMate.API.Models;

/// <summary>
/// Represents how an expense is split among flatmates.
/// Each record shows how much a specific user owes for a specific expense.
/// </summary>
public class ExpenseSplit
{
    [Key]
    public int Id { get; set; }

    public int ExpenseId { get; set; }
    public Expense Expense { get; set; } = null!;

    public int UserId { get; set; }
    public User User { get; set; } = null!;

    [Required]
    [Column(TypeName = "decimal(18,2)")]
    public decimal ShareAmount { get; set; }
}
