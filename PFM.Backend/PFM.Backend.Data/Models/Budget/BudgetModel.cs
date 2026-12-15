using PFM.Backend.Data.Models.Base;
using PFM.Backend.Data.Models.Category;

namespace PFM.Backend.Data.Models.Budget;

/// <summary>
/// Spending limit for one category in one specific month.
/// There is at most one budget per category and month; budgets never recur.
/// Spent amount and overspending are not stored, they are calculated from the transactions.
/// </summary>
public sealed class BudgetModel: BaseModel
{
    public Guid CategoryId { get; set; }
    public CategoryModel Category { get; set; } = null!;

    public int Year { get; set; }

    /// <summary>
    /// Month of the budget, 1 (January) to 12 (December).
    /// </summary>
    public int Month { get; set; }

    /// <summary>
    /// The spending limit in EUR.
    /// </summary>
    public decimal Limit { get; set; }

    /// <summary>
    /// First day of the budget month (inclusive).
    /// </summary>
    public DateOnly PeriodStart => new(Year, Month, 1);

    /// <summary>
    /// First day of the following month (exclusive), so queries can use <c>Date &gt;= start &amp;&amp; Date &lt; end</c>.
    /// </summary>
    public DateOnly PeriodEnd => PeriodStart.AddMonths(1);
}
