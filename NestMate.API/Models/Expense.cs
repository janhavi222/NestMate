using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace NestMate.API.Models;

/// <summary>
/// Represents an expense paid by a user in a flat.
/// An expense can be split among multiple flatmates via ExpenseSplit records.
/// </summary>
public class Expense
{
    [Key]
    public int Id { get; set; }

    [Required]
    [Column(TypeName = "decimal(18,2)")]
    public decimal Amount { get; set; }

    [Required, MaxLength(50)]
    public string Category { get; set; } = string.Empty; // e.g., "Groceries", "Rent", "Utilities"

    [MaxLength(250)]
    public string Description { get; set; } = string.Empty;

    public DateTime CreatedDate { get; set; } = DateTime.UtcNow;

    public DateTime? ModifiedDate { get; set; }

    public int? ModifiedByUserId { get; set; }
    public User? ModifiedByUser { get; set; }

    // Who paid for this expense
    public int PaidByUserId { get; set; }
    public User PaidByUser { get; set; } = null!;

    // Which flat this expense belongs to
    public int FlatId { get; set; }
    public Flat Flat { get; set; } = null!;

    // How this expense is split among members
    public ICollection<ExpenseSplit> Splits { get; set; } = new List<ExpenseSplit>();

    // Edit history
    public ICollection<ExpenseHistory> History { get; set; } = new List<ExpenseHistory>();
}
