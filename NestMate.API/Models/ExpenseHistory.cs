using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace NestMate.API.Models;

/// <summary>
/// Tracks the edit history of an expense - stores the previous state before each modification.
/// </summary>
public class ExpenseHistory
{
    [Key]
    public int Id { get; set; }

    public int ExpenseId { get; set; }
    public Expense Expense { get; set; } = null!;

    [Column(TypeName = "decimal(18,2)")]
    public decimal PreviousAmount { get; set; }

    [MaxLength(50)]
    public string PreviousCategory { get; set; } = string.Empty;

    [MaxLength(250)]
    public string PreviousDescription { get; set; } = string.Empty;

    [MaxLength(50)]
    public string Action { get; set; } = string.Empty; // "Created", "Updated", "Deleted"

    [MaxLength(500)]
    public string ChangesDescription { get; set; } = string.Empty; // e.g. "Amount: ₹500→₹600, Category: Rent→Groceries"

    public int ModifiedByUserId { get; set; }
    public User ModifiedByUser { get; set; } = null!;

    public DateTime ModifiedDate { get; set; } = DateTime.UtcNow;
}
