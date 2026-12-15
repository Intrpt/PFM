using System.ComponentModel.DataAnnotations;

namespace PFM.Backend.Business.Dtos;

/// <summary>
/// A budget together with the actual spending in its month.
/// </summary>
/// <param name="Id">Unique identifier of the budget.</param>
/// <param name="CategoryId">Id of the (expense) category.</param>
/// <param name="CategoryName">Name of the category.</param>
/// <param name="Year">Year of the budget month.</param>
/// <param name="Month">Budget month, 1 to 12.</param>
/// <param name="Limit">The spending limit in EUR.</param>
/// <param name="Spent">Sum of the expenses of the category in that month.</param>
/// <param name="Remaining">Limit minus spent; negative when the budget is exceeded.</param>
/// <param name="IsExceeded">True when more was spent than the limit allows.</param>
/// <param name="ExceededBy">How much the limit was exceeded by; 0 when not exceeded.</param>
public sealed record BudgetStatusDto(
    Guid Id,
    Guid CategoryId,
    string CategoryName,
    int Year,
    int Month,
    decimal Limit,
    decimal Spent,
    decimal Remaining,
    bool IsExceeded,
    decimal ExceededBy);

/// <summary>
/// Request body for creating a budget.
/// </summary>
public sealed record CreateBudgetRequest
{
    /// <summary>
    /// Id of an existing expense category.
    /// </summary>
    [Required]
    public Guid? CategoryId { get; init; }

    /// <summary>
    /// Year of the budget month.
    /// </summary>
    [Range(2000, 2100)]
    public int Year { get; init; }

    /// <summary>
    /// Budget month, 1 to 12.
    /// </summary>
    [Range(1, 12)]
    public int Month { get; init; }

    /// <summary>
    /// Spending limit in EUR; must be positive.
    /// </summary>
    [Range(0.0, double.MaxValue, MinimumIsExclusive = true)]
    public decimal Amount { get; init; }
}

/// <summary>
/// Request body for updating a budget. Only the limit can be changed.
/// </summary>
public sealed record UpdateBudgetRequest
{
    /// <summary>
    /// New spending limit in EUR; must be positive.
    /// </summary>
    [Range(0.0, double.MaxValue, MinimumIsExclusive = true)]
    public decimal Amount { get; init; }
}
