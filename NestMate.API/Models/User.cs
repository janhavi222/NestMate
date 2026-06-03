using System.ComponentModel.DataAnnotations;

namespace NestMate.API.Models;

/// <summary>
/// Represents a registered user in the NestMate platform.
/// A user can belong to a flat (shared living group) and have expenses, notes, and borrowed items.
/// </summary>
public class User
{
    [Key]
    public int Id { get; set; }

    [Required, MaxLength(100)]
    public string Name { get; set; } = string.Empty;

    [Required, MaxLength(150)]
    public string Email { get; set; } = string.Empty;

    [Required]
    public string PasswordHash { get; set; } = string.Empty;

    [Required, MaxLength(20)]
    public string Role { get; set; } = "Member"; // "Admin" or "Member"

    public decimal MonthlyBudget { get; set; }

    // Foreign key to Flat (nullable - user may not belong to a flat yet)
    public int? FlatId { get; set; }
    public Flat? Flat { get; set; }

    // Navigation properties
    public ICollection<Expense> Expenses { get; set; } = new List<Expense>();
    public ICollection<Note> Notes { get; set; } = new List<Note>();
    public ICollection<ExpenseSplit> ExpenseSplits { get; set; } = new List<ExpenseSplit>();
}
