using PFM.Backend.Data.Models.Category;

namespace PFM.Backend.Business.Dtos;

/// <summary>
/// Sum of all transactions of one category in a month.
/// </summary>
/// <param name="CategoryId">Id of the category.</param>
/// <param name="Name">Name of the category.</param>
/// <param name="Type">Income or Expense.</param>
/// <param name="Total">Sum of the transaction amounts.</param>
public sealed record CategoryTotalDto(Guid CategoryId, string Name, CategoryType Type, decimal Total);

/// <summary>
/// Overview of one month. All amounts are in EUR.
/// </summary>
/// <param name="Year">Year of the month.</param>
/// <param name="Month">Month, 1 to 12.</param>
/// <param name="TotalIncome">Sum of all income.</param>
/// <param name="TotalExpenses">Sum of all expenses.</param>
/// <param name="Balance">Income minus expenses.</param>
/// <param name="Categories">Totals per category, highest first.</param>
/// <param name="Budgets">Budget vs. actual for every budget of the month.</param>
/// <param name="TopExpenseCategory">The category with the highest expenses; null when nothing was spent.</param>
public sealed record MonthlySummaryDto(
    int Year,
    int Month,
    decimal TotalIncome,
    decimal TotalExpenses,
    decimal Balance,
    IReadOnlyList<CategoryTotalDto> Categories,
    IReadOnlyList<BudgetStatusDto> Budgets,
    CategoryTotalDto? TopExpenseCategory);
