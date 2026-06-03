using Microsoft.EntityFrameworkCore;
using NestMate.API.Data;
using NestMate.API.DTOs;
using NestMate.API.Models;

namespace NestMate.API.Services;

public class ExpenseService : IExpenseService
{
    private readonly NestMateDbContext _context;

    public ExpenseService(NestMateDbContext context)
    {
        _context = context;
    }

    public async Task<ExpenseResponseDto> AddExpenseAsync(int userId, CreateExpenseDto dto)
    {
        var user = await _context.Users.FindAsync(userId)
            ?? throw new KeyNotFoundException("User not found.");

        if (user.FlatId == null)
            throw new InvalidOperationException("You must belong to a flat to add expenses.");

        var expense = new Expense
        {
            Amount = dto.Amount,
            Category = dto.Category,
            Description = dto.Description,
            PaidByUserId = userId,
            FlatId = user.FlatId.Value,
            CreatedDate = DateTime.UtcNow
        };

        _context.Expenses.Add(expense);
        await _context.SaveChangesAsync();

        // Create splits based on split type
        if (dto.SplitType.Equals("Equal", StringComparison.OrdinalIgnoreCase))
        {
            await CreateEqualSplitsAsync(expense);
        }
        else if (dto.SplitType.Equals("Custom", StringComparison.OrdinalIgnoreCase))
        {
            if (dto.CustomSplits == null || dto.CustomSplits.Count == 0)
                throw new InvalidOperationException("Custom splits must be provided for custom split type.");

            await CreateCustomSplitsAsync(expense, dto.CustomSplits);
        }
        else if (dto.SplitType.Equals("Selected", StringComparison.OrdinalIgnoreCase))
        {
            if (dto.SelectedUserIds == null || dto.SelectedUserIds.Count == 0)
                throw new InvalidOperationException("SelectedUserIds must be provided for selected split type.");

            await CreateSelectedSplitsAsync(expense, dto.SelectedUserIds);
        }
        else
        {
            throw new InvalidOperationException("SplitType must be 'Equal', 'Custom', or 'Selected'.");
        }

        return await GetExpenseResponseAsync(expense.Id);
    }

    public async Task<List<ExpenseResponseDto>> GetFlatExpensesAsync(int flatId)
    {
        var expenses = await _context.Expenses
            .Include(e => e.PaidByUser)
            .Include(e => e.ModifiedByUser)
            .Include(e => e.Splits).ThenInclude(s => s.User)
            .Include(e => e.History).ThenInclude(h => h.ModifiedByUser)
            .Where(e => e.FlatId == flatId)
            .OrderByDescending(e => e.CreatedDate)
            .ToListAsync();

        return expenses.Select(MapToDto).ToList();
    }

    public async Task<MonthlyExpenseDto> GetMonthlyExpensesAsync(int flatId, int year, int month)
    {
        var expenses = await _context.Expenses
            .Include(e => e.PaidByUser)
            .Include(e => e.Splits).ThenInclude(s => s.User)
            .Where(e => e.FlatId == flatId
                && e.CreatedDate.Year == year
                && e.CreatedDate.Month == month)
            .OrderByDescending(e => e.CreatedDate)
            .ToListAsync();

        return new MonthlyExpenseDto
        {
            Month = month,
            Year = year,
            TotalAmount = expenses.Sum(e => e.Amount),
            Expenses = expenses.Select(MapToDto).ToList()
        };
    }

    private async Task CreateEqualSplitsAsync(Expense expense)
    {
        // Get all members of the flat
        var members = await _context.Users
            .Where(u => u.FlatId == expense.FlatId)
            .ToListAsync();

        if (members.Count == 0)
            throw new InvalidOperationException("No members found in the flat.");

        var shareAmount = Math.Round(expense.Amount / members.Count, 2);

        foreach (var member in members)
        {
            _context.ExpenseSplits.Add(new ExpenseSplit
            {
                ExpenseId = expense.Id,
                UserId = member.Id,
                ShareAmount = shareAmount
            });
        }

        await _context.SaveChangesAsync();
    }

    private async Task CreateCustomSplitsAsync(Expense expense, List<CustomSplitDto> customSplits)
    {
        foreach (var split in customSplits)
        {
            _context.ExpenseSplits.Add(new ExpenseSplit
            {
                ExpenseId = expense.Id,
                UserId = split.UserId,
                ShareAmount = split.Amount
            });
        }

        await _context.SaveChangesAsync();
    }

    private async Task CreateSelectedSplitsAsync(Expense expense, List<int> selectedUserIds)
    {
        if (selectedUserIds.Count == 0)
            throw new InvalidOperationException("At least one user must be selected.");

        var shareAmount = Math.Round(expense.Amount / selectedUserIds.Count, 2);

        foreach (var userId in selectedUserIds)
        {
            _context.ExpenseSplits.Add(new ExpenseSplit
            {
                ExpenseId = expense.Id,
                UserId = userId,
                ShareAmount = shareAmount
            });
        }

        await _context.SaveChangesAsync();
    }

    private async Task<ExpenseResponseDto> GetExpenseResponseAsync(int expenseId)
    {
        var expense = await _context.Expenses
            .Include(e => e.PaidByUser)
            .Include(e => e.ModifiedByUser)
            .Include(e => e.Splits).ThenInclude(s => s.User)
            .Include(e => e.History).ThenInclude(h => h.ModifiedByUser)
            .FirstAsync(e => e.Id == expenseId);

        return MapToDto(expense);
    }

    public async Task<ExpenseResponseDto> UpdateExpenseAsync(int userId, int expenseId, UpdateExpenseDto dto)
    {
        var expense = await _context.Expenses
            .Include(e => e.Splits)
            .FirstOrDefaultAsync(e => e.Id == expenseId)
            ?? throw new KeyNotFoundException("Expense not found.");

        var user = await _context.Users.FindAsync(userId)
            ?? throw new KeyNotFoundException("User not found.");

        // Detect actual changes
        var changes = new List<string>();
        bool amountChanged = dto.Amount.HasValue && dto.Amount.Value != expense.Amount;
        bool categoryChanged = dto.Category != null && dto.Category != expense.Category;
        bool descriptionChanged = dto.Description != null && dto.Description != expense.Description;

        if (amountChanged) changes.Add($"Amount: ₹{expense.Amount}→₹{dto.Amount!.Value}");
        if (categoryChanged) changes.Add($"Category: {expense.Category}→{dto.Category}");
        if (descriptionChanged) changes.Add($"Description: {expense.Description}→{dto.Description}");

        // Only save history and update if something actually changed
        if (changes.Count == 0)
        {
            return await GetExpenseResponseAsync(expenseId);
        }

        _context.ExpenseHistories.Add(new ExpenseHistory
        {
            ExpenseId = expense.Id,
            PreviousAmount = expense.Amount,
            PreviousCategory = expense.Category,
            PreviousDescription = expense.Description,
            Action = "Updated",
            ChangesDescription = string.Join(", ", changes),
            ModifiedByUserId = userId,
            ModifiedDate = DateTime.UtcNow
        });

        // Update fields
        if (amountChanged) expense.Amount = dto.Amount!.Value;
        if (categoryChanged) expense.Category = dto.Category!;
        if (descriptionChanged) expense.Description = dto.Description!;
        expense.ModifiedDate = DateTime.UtcNow;
        expense.ModifiedByUserId = userId;

        // Recreate splits only if amount actually changed
        if (amountChanged)
        {
            _context.ExpenseSplits.RemoveRange(expense.Splits);
            await _context.SaveChangesAsync();

            var splitType = dto.SplitType ?? "Equal";
            if (splitType.Equals("Equal", StringComparison.OrdinalIgnoreCase))
            {
                await CreateEqualSplitsAsync(expense);
            }
            else if (splitType.Equals("Selected", StringComparison.OrdinalIgnoreCase) && dto.SelectedUserIds != null)
            {
                await CreateSelectedSplitsAsync(expense, dto.SelectedUserIds);
            }
            else if (splitType.Equals("Custom", StringComparison.OrdinalIgnoreCase) && dto.CustomSplits != null)
            {
                await CreateCustomSplitsAsync(expense, dto.CustomSplits);
            }
            else
            {
                await CreateEqualSplitsAsync(expense);
            }
        }
        else
        {
            await _context.SaveChangesAsync();
        }
        return await GetExpenseResponseAsync(expenseId);
    }

    public async Task DeleteExpenseAsync(int userId, int expenseId)
    {
        var expense = await _context.Expenses
            .Include(e => e.Splits)
            .FirstOrDefaultAsync(e => e.Id == expenseId)
            ?? throw new KeyNotFoundException("Expense not found.");

        // Save deletion history
        _context.ExpenseHistories.Add(new ExpenseHistory
        {
            ExpenseId = expense.Id,
            PreviousAmount = expense.Amount,
            PreviousCategory = expense.Category,
            PreviousDescription = expense.Description,
            Action = "Deleted",
            ModifiedByUserId = userId,
            ModifiedDate = DateTime.UtcNow
        });

        _context.ExpenseSplits.RemoveRange(expense.Splits);
        _context.Expenses.Remove(expense);
        await _context.SaveChangesAsync();
    }

    public async Task<List<ExpenseHistoryDto>> GetExpenseHistoryAsync(int expenseId)
    {
        return await _context.ExpenseHistories
            .Where(h => h.ExpenseId == expenseId)
            .OrderByDescending(h => h.ModifiedDate)
            .Select(h => new ExpenseHistoryDto
            {
                PreviousAmount = h.PreviousAmount,
                PreviousCategory = h.PreviousCategory,
                PreviousDescription = h.PreviousDescription,
                Action = h.Action,
                ModifiedByUserName = h.ModifiedByUser.Name,
                ModifiedDate = h.ModifiedDate
            })
            .ToListAsync();
    }

    private static ExpenseResponseDto MapToDto(Expense expense)
    {
        return new ExpenseResponseDto
        {
            Id = expense.Id,
            Amount = expense.Amount,
            Category = expense.Category,
            Description = expense.Description,
            CreatedDate = expense.CreatedDate,
            ModifiedDate = expense.ModifiedDate,
            ModifiedByUserName = expense.ModifiedByUser?.Name,
            PaidByUserName = expense.PaidByUser.Name,
            PaidByUserId = expense.PaidByUserId,
            Splits = expense.Splits.Select(s => new ExpenseSplitResponseDto
            {
                UserId = s.UserId,
                UserName = s.User.Name,
                ShareAmount = s.ShareAmount
            }).ToList(),
            History = expense.History?.OrderByDescending(h => h.ModifiedDate).Select(h => new ExpenseHistoryDto
            {
                PreviousAmount = h.PreviousAmount,
                PreviousCategory = h.PreviousCategory,
                PreviousDescription = h.PreviousDescription,
                Action = h.Action,
                ChangesDescription = h.ChangesDescription,
                ModifiedByUserName = h.ModifiedByUser?.Name ?? "",
                ModifiedDate = h.ModifiedDate
            }).ToList() ?? new()
        };
    }
}
