using PFM.Backend.Business.Dtos;

namespace PFM.Backend.Business.Managers;

/// <summary>
/// Use cases for monthly budgets (spending limits per expense category).
/// </summary>
public interface IBudgetManager
{
    /// <summary>
    /// Lists budgets with their budget-vs-actual status, optionally only for one month or year.
    /// </summary>
    /// <exception cref="Exceptions.InvalidPeriodException">Month is set without year, or a value is out of range.</exception>
    Task<IReadOnlyList<BudgetStatusDto>> GetAllAsync(int? year = null, int? month = null, Guid? categoryId = null, CancellationToken cancellationToken = default);

    /// <summary>
    /// Gets one budget with its budget-vs-actual status.
    /// </summary>
    /// <exception cref="Exceptions.NotFoundException">The budget does not exist.</exception>
    Task<BudgetStatusDto> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);

    /// <summary>
    /// Creates a budget for an expense category and month.
    /// </summary>
    /// <exception cref="Exceptions.InvalidReferenceException">The category does not exist.</exception>
    /// <exception cref="Exceptions.InvalidCategoryTypeException">The category is not an expense category.</exception>
    /// <exception cref="Exceptions.ConflictException">The category already has a budget for that month.</exception>
    Task<BudgetStatusDto> CreateAsync(CreateBudgetRequest request, CancellationToken cancellationToken = default);

    /// <summary>
    /// Changes the limit of a budget.
    /// </summary>
    /// <exception cref="Exceptions.NotFoundException">The budget does not exist.</exception>
    Task UpdateAsync(Guid id, UpdateBudgetRequest request, CancellationToken cancellationToken = default);

    /// <summary>
    /// Deletes a budget.
    /// </summary>
    /// <exception cref="Exceptions.NotFoundException">The budget does not exist.</exception>
    Task DeleteAsync(Guid id, CancellationToken cancellationToken = default);
}
