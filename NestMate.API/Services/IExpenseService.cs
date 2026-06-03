using NestMate.API.DTOs;

namespace NestMate.API.Services;

public interface IExpenseService
{
    Task<ExpenseResponseDto> AddExpenseAsync(int userId, CreateExpenseDto dto);
    Task<ExpenseResponseDto> UpdateExpenseAsync(int userId, int expenseId, UpdateExpenseDto dto);
    Task DeleteExpenseAsync(int userId, int expenseId);
    Task<List<ExpenseResponseDto>> GetFlatExpensesAsync(int flatId);
    Task<MonthlyExpenseDto> GetMonthlyExpensesAsync(int flatId, int year, int month);
    Task<List<ExpenseHistoryDto>> GetExpenseHistoryAsync(int expenseId);
}
