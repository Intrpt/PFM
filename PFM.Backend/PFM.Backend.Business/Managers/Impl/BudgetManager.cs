using Microsoft.EntityFrameworkCore;
using PFM.Backend.Business.Common;
using PFM.Backend.Business.Dtos;
using PFM.Backend.Business.Exceptions;
using PFM.Backend.Data.Models.Budget;
using PFM.Backend.Data.Models.Category;
using PFM.Backend.Data.Models.Transaction;
using PFM.Backend.DataAccess.Services;

namespace PFM.Backend.Business.Managers.Impl;

/// <inheritdoc />
public sealed class BudgetManager(
    IBudgetService budgetService,
    ICategoryService categoryService,
    ITransactionService transactionService) : IBudgetManager
{
    private const string EntityName = "Budget";

    /// <inheritdoc />
    public async Task<IReadOnlyList<BudgetStatusDto>> GetAllAsync(int? year = null, int? month = null,
        Guid? categoryId = null, CancellationToken cancellationToken = default)
    {
        DatePeriod.CreateOptional(year, month); // validates year and month

        var query = budgetService.Select(null, b => b.Category).AsNoTracking();

        if (year is { } filterYear)
        {
            query = query.Where(b => b.Year == filterYear);
        }

        if (month is { } filterMonth)
        {
            query = query.Where(b => b.Month == filterMonth);
        }
        
        if (categoryId is { } categoryIdGuid)
        {
            query = query.Where(b => b.CategoryId == categoryIdGuid);
        }

        var budgets = await query
            .OrderByDescending(b => b.Year)
            .ThenByDescending(b => b.Month)
            .ThenBy(b => b.Category.Name)
            .ToListAsync(cancellationToken);

        var transactions = await LoadTransactionsAsync(budgets, cancellationToken);

        return budgets.Select(b => b.ToStatusDto(transactions)).ToList();
    }

    /// <inheritdoc />
    public async Task<BudgetStatusDto> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var budget = await budgetService.Select(b => b.Id == id, b => b.Category)
                         .AsNoTracking()
                         .FirstOrDefaultAsync(cancellationToken)
                     ?? throw NotFoundException.For(EntityName, id);

        return await ToStatusDtoAsync(budget, cancellationToken);
    }

    /// <inheritdoc />
    public async Task<BudgetStatusDto> CreateAsync(CreateBudgetRequest request,
        CancellationToken cancellationToken = default)
    {
        var categoryId = request.CategoryId!.Value; // [Required] guarantees a value
        DatePeriod.CreateMonth(request.Year, request.Month); // validates year and month

        // Tracked on purpose: the category becomes the navigation of the new budget,
        // so EF must know it already exists and not try to insert it again.
        var category = await categoryService.FindAsync(categoryId, cancellationToken)
                       ?? throw new InvalidReferenceException(nameof(request.CategoryId), "Category", categoryId);

        if (category.Type != CategoryType.Expense)
        {
            throw new InvalidCategoryTypeException(nameof(request.CategoryId),
                $"Budgets can only be set for expense categories; '{category.Name}' is an income category.");
        }

        var alreadyExists = await budgetService
            .Select(b => b.CategoryId == categoryId && b.Year == request.Year && b.Month == request.Month)
            .AsNoTracking()
            .AnyAsync(cancellationToken);

        if (alreadyExists)
        {
            throw new ConflictException(
                $"Category '{category.Name}' already has a budget for {request.Month:00}/{request.Year}.");
        }

        var budget = new BudgetModel
        {
            CategoryId = category.Id,
            Category = category,
            Year = request.Year,
            Month = request.Month,
            Limit = request.Amount
        };

        await budgetService.InsertAsync(budget, cancellationToken);
        return await ToStatusDtoAsync(budget, cancellationToken);
    }

    /// <inheritdoc />
    public async Task UpdateAsync(Guid id, UpdateBudgetRequest request, CancellationToken cancellationToken = default)
    {
        // Tracked (FindAsync), so UpdateAsync only writes the changed limit column.
        var budget = await budgetService.FindAsync(id, cancellationToken)
                     ?? throw NotFoundException.For(EntityName, id);

        // Category and month are fixed; to move a budget, delete it and create a new one.
        budget.Limit = request.Amount;

        await budgetService.UpdateAsync(budget, cancellationToken);
    }

    /// <inheritdoc />
    public async Task DeleteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var deleted = await budgetService.DeleteAsync(id, cancellationToken);
        if (!deleted)
        {
            throw NotFoundException.For(EntityName, id);
        }
    }

    private async Task<BudgetStatusDto> ToStatusDtoAsync(BudgetModel budget, CancellationToken cancellationToken)
    {
        var transactions = await LoadTransactionsAsync([budget], cancellationToken);
        return budget.ToStatusDto(transactions);
    }

    /// <summary>
    /// Loads all transactions that may count towards the given budgets: same categories, within the
    /// overall date range. <see cref="DtoMappings.ToStatusDto"/> then picks the exact ones per budget.
    /// </summary>
    private async Task<List<TransactionModel>> LoadTransactionsAsync(IReadOnlyCollection<BudgetModel> budgets,
        CancellationToken cancellationToken)
    {
        if (budgets.Count == 0)
        {
            return [];
        }

        var categoryIds = budgets.Select(b => b.CategoryId).Distinct().ToList();
        var from = budgets.Min(b => b.PeriodStart);
        var to = budgets.Max(b => b.PeriodEnd);

        return await transactionService
            .Select(t => categoryIds.Contains(t.CategoryId) && t.Date >= from && t.Date < to)
            .Include(t => t.Category)
            .AsNoTracking()
            .ToListAsync(cancellationToken);
    }
}
