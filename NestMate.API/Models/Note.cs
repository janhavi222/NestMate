using System.ComponentModel.DataAnnotations;

namespace NestMate.API.Models;

/// <summary>
/// Represents a personal or shared note.
/// If IsShared is true, the note is visible to all flat members.
/// </summary>
public class Note
{
    [Key]
    public int Id { get; set; }

    [Required, MaxLength(200)]
    public string Title { get; set; } = string.Empty;

    [Required]
    public string Content { get; set; } = string.Empty;

    public bool IsShared { get; set; }

    public DateTime? ReminderDate { get; set; }

    [MaxLength(50)]
    public string Category { get; set; } = string.Empty;

    public DateTime CreatedDate { get; set; } = DateTime.UtcNow;

    // Who created this note
    public int UserId { get; set; }
    public User User { get; set; } = null!;

    // If shared, which flat it belongs to (nullable for personal notes)
    public int? FlatId { get; set; }
    public Flat? Flat { get; set; }
}
