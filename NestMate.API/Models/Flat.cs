using System.ComponentModel.DataAnnotations;

namespace NestMate.API.Models;

/// <summary>
/// Represents a shared living group (flat/apartment).
/// Multiple users can belong to one flat.
/// </summary>
public class Flat
{
    [Key]
    public int Id { get; set; }

    [Required, MaxLength(100)]
    public string FlatName { get; set; } = string.Empty;

    public DateTime CreatedDate { get; set; } = DateTime.UtcNow;

    // A unique code that others can use to join this flat
    [MaxLength(10)]
    public string JoinCode { get; set; } = string.Empty;

    // Navigation properties
    public ICollection<User> Members { get; set; } = new List<User>();
    public ICollection<Expense> Expenses { get; set; } = new List<Expense>();
    public ICollection<Note> SharedNotes { get; set; } = new List<Note>();
}
