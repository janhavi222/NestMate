using System.ComponentModel.DataAnnotations;

namespace NestMate.API.DTOs;

// ===== NOTE DTOs =====

public class CreateNoteDto
{
    [Required, MaxLength(200)]
    public string Title { get; set; } = string.Empty;

    [Required]
    public string Content { get; set; } = string.Empty;

    public bool IsShared { get; set; }

    public DateTime? ReminderDate { get; set; }

    [MaxLength(50)]
    public string Category { get; set; } = string.Empty;
}

public class UpdateNoteDto
{
    [MaxLength(200)]
    public string? Title { get; set; }

    public string? Content { get; set; }

    public DateTime? ReminderDate { get; set; }

    [MaxLength(50)]
    public string? Category { get; set; }
}

public class NoteResponseDto
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Content { get; set; } = string.Empty;
    public bool IsShared { get; set; }
    public DateTime? ReminderDate { get; set; }
    public string Category { get; set; } = string.Empty;
    public DateTime CreatedDate { get; set; }
    public string CreatedByUserName { get; set; } = string.Empty;
}
