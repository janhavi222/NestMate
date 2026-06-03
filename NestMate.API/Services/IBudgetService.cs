using NestMate.API.DTOs;

namespace NestMate.API.Services;

public interface IBudgetService
{
    Task<BudgetResponseDto> SetBudgetAsync(int userId, SetBudgetDto dto);
    Task<BudgetResponseDto> GetBudgetStatusAsync(int userId);
}
