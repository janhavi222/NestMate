using System.ComponentModel.DataAnnotations;

namespace NestMate.API.DTOs;

// ===== FLAT DTOs =====

public class CreateFlatDto
{
    [Required, MaxLength(100)]
    public string FlatName { get; set; } = string.Empty;
}

public class JoinFlatDto
{
    [Required]
    public string JoinCode { get; set; } = string.Empty;
}

public class UpdateFlatDto
{
    [Required, MaxLength(100)]
    public string FlatName { get; set; } = string.Empty;
}

public class FlatResponseDto
{
    public int Id { get; set; }
    public string FlatName { get; set; } = string.Empty;
    public string JoinCode { get; set; } = string.Empty;
    public DateTime CreatedDate { get; set; }
    public List<FlatMemberDto> Members { get; set; } = new();
}

public class FlatMemberDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Role { get; set; } = string.Empty;
}
