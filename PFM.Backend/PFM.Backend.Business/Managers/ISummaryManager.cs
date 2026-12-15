using PFM.Backend.Business.Dtos;

namespace PFM.Backend.Business.Managers;

/// <summary>
/// Builds the monthly overview.
/// </summary>
public interface ISummaryManager
{
    /// <summary>
    /// Builds the summary of one month: totals, totals per category, budgets and the largest expense category.
    /// </summary>
    /// <param name="year">Year, 2000 to 2100.</param>
    /// <param name="month">Month, 1 to 12.</param>
    /// <param name="cancellationToken">Cancels the database queries.</param>
    /// <exception cref="Exceptions.InvalidPeriodException">Year or month is out of range.</exception>
    Task<MonthlySummaryDto> GetMonthlySummaryAsync(int year, int month, CancellationToken cancellationToken = default);
}
