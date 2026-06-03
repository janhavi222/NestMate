using System.ComponentModel.DataAnnotations;

namespace NestMate.API.DTOs;

// ===== BORROWED ITEM DTOs =====

public class CreateBorrowedItemDto
{
    [Required, MaxLength(150)]
    public string ItemName { get; set; } = string.Empty;

    [Required]
    public int BorrowedById { get; set; }

    public DateTime? ReminderDate { get; set; }
}

public class BorrowedItemResponseDto
{
    public int Id { get; set; }
    public string ItemName { get; set; } = string.Empty;
    public string OwnerName { get; set; } = string.Empty;
    public int OwnerId { get; set; }
    public string BorrowedByName { get; set; } = string.Empty;
    public int BorrowedById { get; set; }
    public DateTime BorrowDate { get; set; }
    public DateTime? ReturnDate { get; set; }
    public bool IsReturned { get; set; }
    public DateTime? ReminderDate { get; set; }
}
