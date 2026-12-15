using PFM.Backend.Data.Models.Budget;
using PFM.Backend.Data.Models.Category;
using PFM.Backend.Data.Models.Transaction;

namespace PFM.Backend.Business.Dtos;

/// <summary>
/// Maps EF models to DTOs. Internal, so EF models never leave the business layer.
/// </summary>
internal static class DtoMappings
{
    /// <summary>
    /// Maps a category to its DTO.
    /// </summary>
    public static CategoryDto ToDto(this CategoryModel category) =>
        new(category.Id, category.Name, category.Type);

    /// <summary>
    /// Maps a transaction to its DTO. <see cref="TransactionModel.Category"/> must be loaded.
    /// </summary>
    public static TransactionDto ToDto(this TransactionModel transaction) =>
        new(
            transaction.Id,
            transaction.Name,
            transaction.Date,
            transaction.Amount,
            transaction.CategoryId,
            transaction.Category.Name,
            transaction.Category.Type);

    /// <summary>
    /// Compares a budget with the actual spending and maps it to a <see cref="BudgetStatusDto"/>.
    /// <see cref="BudgetModel.Category"/> must be loaded.
    /// </summary>
    /// <param name="budget">The budget to evaluate.</param>
    /// <param name="transactions">
    /// Candidate transactions. Only those of the budget's category and month are counted,
    /// so passing more than needed is fine.
    /// </param>
    public static BudgetStatusDto ToStatusDto(this BudgetModel budget, IEnumerable<TransactionModel> transactions)
    {
        var limit = budget.Limit;

        var spent = transactions
            .Where(t => t.CategoryId == budget.CategoryId
                        && t.Date >= budget.PeriodStart
                        && t.Date < budget.PeriodEnd
                        && t.Category.Type == CategoryType.Expense)
            .Sum(t => t.Amount);

        var remaining = limit - spent;
        var isExceeded = spent > limit;
        var exceededBy = isExceeded ? spent - limit : 0m;
        
        return new BudgetStatusDto(
            budget.Id,
            budget.CategoryId,
            budget.Category.Name,
            budget.Year,
            budget.Month,
            limit,
            spent,
            remaining,
            isExceeded,
            exceededBy);
    }
}
