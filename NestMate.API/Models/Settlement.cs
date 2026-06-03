using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace NestMate.API.Models;

/// <summary>
/// Represents a settlement/payment between flatmates.
/// </summary>
public class Settlement
{
    [Key]
    public int Id { get; set; }

    public int PaidByUserId { get; set; }
    public User PaidByUser { get; set; } = null!;

    public int PaidToUserId { get; set; }
    public User PaidToUser { get; set; } = null!;

    [Required]
    [Column(TypeName = "decimal(18,2)")]
    public decimal Amount { get; set; }

    public int FlatId { get; set; }
    public Flat Flat { get; set; } = null!;

    public DateTime CreatedDate { get; set; } = DateTime.UtcNow;

    [MaxLength(200)]
    public string Note { get; set; } = string.Empty;
}
