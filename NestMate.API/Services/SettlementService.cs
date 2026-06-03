using Microsoft.EntityFrameworkCore;
using NestMate.API.Data;
using NestMate.API.DTOs;
using NestMate.API.Models;

namespace NestMate.API.Services;

public class SettlementService : ISettlementService
{
    private readonly NestMateDbContext _context;

    public SettlementService(NestMateDbContext context)
    {
        _context = context;
    }

    public async Task<SettlementResponseDto> SettleUpAsync(int userId, CreateSettlementDto dto)
    {
        var user = await _context.Users.FindAsync(userId)
            ?? throw new KeyNotFoundException("User not found.");

        if (user.FlatId == null)
            throw new InvalidOperationException("You must belong to a flat.");

        var settlement = new Settlement
        {
            PaidByUserId = userId,
            PaidToUserId = dto.PaidToUserId,
            Amount = dto.Amount,
            FlatId = user.FlatId.Value,
            Note = dto.Note,
            CreatedDate = DateTime.UtcNow
        };

        _context.Settlements.Add(settlement);
        await _context.SaveChangesAsync();

        var paidToUser = await _context.Users.FindAsync(dto.PaidToUserId);

        return new SettlementResponseDto
        {
            Id = settlement.Id,
            PaidByUserId = userId,
            PaidByUserName = user.Name,
            PaidToUserId = dto.PaidToUserId,
            PaidToUserName = paidToUser?.Name ?? "",
            Amount = settlement.Amount,
            Note = settlement.Note,
            CreatedDate = settlement.CreatedDate
        };
    }

    public async Task<List<SettlementResponseDto>> GetFlatSettlementsAsync(int flatId)
    {
        return await _context.Settlements
            .Where(s => s.FlatId == flatId)
            .OrderByDescending(s => s.CreatedDate)
            .Select(s => new SettlementResponseDto
            {
                Id = s.Id,
                PaidByUserId = s.PaidByUserId,
                PaidByUserName = s.PaidByUser.Name,
                PaidToUserId = s.PaidToUserId,
                PaidToUserName = s.PaidToUser.Name,
                Amount = s.Amount,
                Note = s.Note,
                CreatedDate = s.CreatedDate
            })
            .ToListAsync();
    }

    public async Task<BalanceSummaryDto> GetBalancesAsync(int flatId)
    {
        var members = await _context.Users
            .Where(u => u.FlatId == flatId)
            .ToListAsync();

        var expenses = await _context.Expenses
            .Include(e => e.Splits)
            .Where(e => e.FlatId == flatId)
            .ToListAsync();

        var settlements = await _context.Settlements
            .Where(s => s.FlatId == flatId)
            .ToListAsync();

        // Calculate net balance for each member
        var balances = new Dictionary<int, decimal>();
        foreach (var m in members) balances[m.Id] = 0;

        // For each expense: payer gets credit, each split person gets debited
        foreach (var expense in expenses)
        {
            if (balances.ContainsKey(expense.PaidByUserId))
                balances[expense.PaidByUserId] += expense.Amount;

            foreach (var split in expense.Splits)
            {
                if (balances.ContainsKey(split.UserId))
                    balances[split.UserId] -= split.ShareAmount;
            }
        }

        // For settlements: payer gets debited, receiver gets credited
        foreach (var s in settlements)
        {
            if (balances.ContainsKey(s.PaidByUserId))
                balances[s.PaidByUserId] -= s.Amount;
            if (balances.ContainsKey(s.PaidToUserId))
                balances[s.PaidToUserId] += s.Amount;
        }

        var balanceDtos = members.Select(m => new BalanceDto
        {
            UserId = m.Id,
            UserName = m.Name,
            NetBalance = balances.GetValueOrDefault(m.Id, 0)
        }).ToList();

        // Simplify debts
        var simplification = SimplifyDebts(balanceDtos, members);

        return new BalanceSummaryDto
        {
            Balances = balanceDtos,
            Simplification = simplification
        };
    }

    public async Task<List<FlatmateProfileDto>> GetFlatmateProfilesAsync(int flatId)
    {
        var members = await _context.Users
            .Where(u => u.FlatId == flatId)
            .ToListAsync();

        var now = DateTime.UtcNow;
        var expenses = await _context.Expenses
            .Include(e => e.Splits)
            .Where(e => e.FlatId == flatId)
            .ToListAsync();

        var settlements = await _context.Settlements
            .Where(s => s.FlatId == flatId)
            .ToListAsync();

        var thisMonthExpenses = expenses
            .Where(e => e.CreatedDate.Year == now.Year && e.CreatedDate.Month == now.Month)
            .ToList();

        var profiles = new List<FlatmateProfileDto>();

        foreach (var member in members)
        {
            // Total this user has paid for others
            var totalPaid = expenses.Where(e => e.PaidByUserId == member.Id).Sum(e => e.Amount);

            // Total this user owes (sum of their splits)
            var totalOwed = expenses.SelectMany(e => e.Splits)
                .Where(s => s.UserId == member.Id)
                .Sum(s => s.ShareAmount);

            // Settlement adjustments
            var settledPaid = settlements.Where(s => s.PaidByUserId == member.Id).Sum(s => s.Amount);
            var settledReceived = settlements.Where(s => s.PaidToUserId == member.Id).Sum(s => s.Amount);

            var netBalance = totalPaid - totalOwed - settledPaid + settledReceived;

            // This month spending (their share of splits)
            var spentThisMonth = thisMonthExpenses.SelectMany(e => e.Splits)
                .Where(s => s.UserId == member.Id)
                .Sum(s => s.ShareAmount);

            var budgetPct = member.MonthlyBudget > 0
                ? (double)(spentThisMonth / member.MonthlyBudget * 100)
                : 0;

            // Spending by category
            var byCategory = expenses
                .Where(e => e.Splits.Any(s => s.UserId == member.Id))
                .GroupBy(e => e.Category)
                .Select(g => new CategorySpendingDto
                {
                    Category = g.Key,
                    Amount = g.SelectMany(e => e.Splits)
                        .Where(s => s.UserId == member.Id)
                        .Sum(s => s.ShareAmount)
                })
                .OrderByDescending(c => c.Amount)
                .ToList();

            profiles.Add(new FlatmateProfileDto
            {
                UserId = member.Id,
                Name = member.Name,
                Email = member.Email,
                Role = member.Role,
                TotalPaid = totalPaid,
                TotalOwed = totalOwed,
                NetBalance = netBalance,
                MonthlyBudget = member.MonthlyBudget,
                SpentThisMonth = spentThisMonth,
                BudgetPercentage = budgetPct,
                SpendingByCategory = byCategory
            });
        }

        return profiles;
    }

    private List<OwesDto> SimplifyDebts(List<BalanceDto> balances, List<User> members)
    {
        var result = new List<OwesDto>();
        var debtors = balances.Where(b => b.NetBalance < 0)
            .Select(b => new { b.UserId, b.UserName, Amount = -b.NetBalance })
            .OrderByDescending(b => b.Amount).ToList();
        var creditors = balances.Where(b => b.NetBalance > 0)
            .Select(b => new { b.UserId, b.UserName, b.NetBalance })
            .OrderByDescending(b => b.NetBalance).ToList();

        var debtAmounts = debtors.ToDictionary(d => d.UserId, d => d.Amount);
        var creditAmounts = creditors.ToDictionary(c => c.UserId, c => c.NetBalance);

        foreach (var debtor in debtors)
        {
            foreach (var creditor in creditors)
            {
                if (debtAmounts[debtor.UserId] <= 0) break;
                if (creditAmounts[creditor.UserId] <= 0) continue;

                var amount = Math.Min(debtAmounts[debtor.UserId], creditAmounts[creditor.UserId]);
                if (amount > 0)
                {
                    result.Add(new OwesDto
                    {
                        FromUserId = debtor.UserId,
                        FromUserName = debtor.UserName,
                        ToUserId = creditor.UserId,
                        ToUserName = creditor.UserName,
                        Amount = Math.Round(amount, 2)
                    });
                    debtAmounts[debtor.UserId] -= amount;
                    creditAmounts[creditor.UserId] -= amount;
                }
            }
        }

        return result;
    }
}
