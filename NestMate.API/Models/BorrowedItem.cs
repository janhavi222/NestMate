using System.ComponentModel.DataAnnotations;

namespace NestMate.API.Models;

/// <summary>
/// Tracks items borrowed between flatmates.
/// Helps avoid "who has my charger?" situations.
/// </summary>
public class BorrowedItem
{
    [Key]
    public int Id { get; set; }

    [Required, MaxLength(150)]
    public string ItemName { get; set; } = string.Empty;

    // The person who owns the item
    public int OwnerId { get; set; }
    public User Owner { get; set; } = null!;

    // The person who borrowed the item
    public int BorrowedById { get; set; }
    public User BorrowedBy { get; set; } = null!;

    public DateTime BorrowDate { get; set; } = DateTime.UtcNow;

    public DateTime? ReturnDate { get; set; }

    public bool IsReturned { get; set; }

    public DateTime? ReminderDate { get; set; }
}
