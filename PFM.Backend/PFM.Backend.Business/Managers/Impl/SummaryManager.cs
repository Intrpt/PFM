using Microsoft.EntityFrameworkCore;
using PFM.Backend.Business.Common;
using PFM.Backend.Business.Dtos;
using PFM.Backend.Data.Models.Category;
using PFM.Backend.DataAccess.Services;

namespace PFM.Backend.Business.Managers.Impl;

/// <inheritdoc />
public sealed class SummaryManager(
    ITransactionService transactionService,
    IBudgetManager budgetManager) : ISummaryManager
{
    /// <inheritdoc />
    public async Task<MonthlySummaryDto> GetMonthlySummaryAsync(int year, int month,
        CancellationToken cancellationToken = default)
    {
        var period = DatePeriod.CreateMonth(year, month);

        var query = transactionService.Select(
                t => t.Date >= period.Start && t.Date < period.End,
                t => t.Category)
            .AsNoTracking();

        // Sum in memory: the data volume is small and SQLite cannot sum decimals.
        var transactions = await query.ToListAsync(cancellationToken);

        var categories = transactions
            .GroupBy(t => t.CategoryId)
            .Select(g =>
            {
                var category = g.First().Category;
                return new CategoryTotalDto(category.Id, category.Name, category.Type, g.Sum(t => t.Amount));
            })
            .OrderByDescending(c => c.Total)
            .ThenBy(c => c.Name)
            .ToList();

        var totalIncome = categories.Where(c => c.Type == CategoryType.Income).Sum(c => c.Total);
        var totalExpenses = categories.Where(c => c.Type == CategoryType.Expense).Sum(c => c.Total);
        var topExpenseCategory = categories.FirstOrDefault(c => c.Type == CategoryType.Expense);

        // Reuse the budget-vs-actual calculation of the budget manager.
        var budgets = await budgetManager.GetAllAsync(year, month, null, cancellationToken);

        return new MonthlySummaryDto(
            year,
            month,
            totalIncome,
            totalExpenses,
            totalIncome - totalExpenses,
            categories,
            budgets,
            topExpenseCategory);
    }
}
