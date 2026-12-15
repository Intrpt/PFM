using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using PFM.Backend.Business.Dtos;
using PFM.Backend.Business.Managers;

namespace PFM.Backend.Api.Controllers;

/// <summary>
/// Monthly overviews: income, expenses, categories and budgets.
/// </summary>
/// <remarks>
/// Business exceptions thrown by the manager are turned into problem details responses
/// by <see cref="ErrorHandling.BusinessExceptionHandler"/>.
/// </remarks>
[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public sealed class SummariesController(ISummaryManager summaryManager) : ControllerBase
{
    /// <summary>
    /// Gets the summary of one month, e.g. <c>api/summaries/2025/3</c>. All amounts are in EUR.
    /// </summary>
    /// <param name="year">Year of the month, e.g. 2025.</param>
    /// <param name="month">Month, 1 to 12.</param>
    [HttpGet("{year:int}/{month:int}")]
    [ProducesResponseType<MonthlySummaryDto>(StatusCodes.Status200OK)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<MonthlySummaryDto>> Get(int year, int month,
        CancellationToken cancellationToken) =>
        await summaryManager.GetMonthlySummaryAsync(year, month, cancellationToken);
}
