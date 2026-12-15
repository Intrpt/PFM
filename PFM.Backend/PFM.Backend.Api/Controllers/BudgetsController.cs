using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using PFM.Backend.Business.Dtos;
using PFM.Backend.Business.Managers;

namespace PFM.Backend.Api.Controllers;

/// <summary>
/// Monthly spending limits per expense category, each returned with its budget-vs-actual status.
/// </summary>
/// <remarks>
/// Business exceptions thrown by the manager are turned into problem details responses
/// by <see cref="ErrorHandling.BusinessExceptionHandler"/>.
/// </remarks>
[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public sealed class BudgetsController(IBudgetManager budgetManager) : ControllerBase
{
    /// <summary>
    /// Lists budgets with their status. Filter a month with <c>year</c> and <c>month</c>, e.g. 2025 and 3,
    /// or a whole year with <c>year</c> alone (<c>month</c> requires <c>year</c>).
    /// </summary>
    /// <param name="year">Year to show, e.g. 2025.</param>
    /// <param name="month">Month to show, 1 to 12. Requires <paramref name="year"/>.</param>
    /// <param name="categoryId">Only budgets of this category.</param>
    [HttpGet]
    [ProducesResponseType<IReadOnlyList<BudgetStatusDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<IReadOnlyList<BudgetStatusDto>>> GetAll([FromQuery] int? year,
        [FromQuery] int? month, [FromQuery] Guid? categoryId, CancellationToken cancellationToken) =>
        Ok(await budgetManager.GetAllAsync(year, month, categoryId, cancellationToken));

    /// <summary>
    /// Gets one budget with its status.
    /// </summary>
    /// <param name="id">Id of the budget.</param>
    [HttpGet("{id:guid}")]
    [ProducesResponseType<BudgetStatusDto>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<BudgetStatusDto>> GetById(Guid id, CancellationToken cancellationToken) =>
        await budgetManager.GetByIdAsync(id, cancellationToken);

    /// <summary>
    /// Creates a budget for an expense category and month.
    /// </summary>
    [HttpPost]
    [ProducesResponseType<BudgetStatusDto>(StatusCodes.Status201Created)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<BudgetStatusDto>> Create(CreateBudgetRequest request,
        CancellationToken cancellationToken)
    {
        var budget = await budgetManager.CreateAsync(request, cancellationToken);
        return CreatedAtAction(nameof(GetById), new { id = budget.Id }, budget);
    }

    /// <summary>
    /// Changes the limit of a budget. Category and month cannot be changed.
    /// </summary>
    /// <param name="id">Id of the budget.</param>
    [HttpPut("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Update(Guid id, UpdateBudgetRequest request,
        CancellationToken cancellationToken)
    {
        await budgetManager.UpdateAsync(id, request, cancellationToken);
        return NoContent();
    }

    /// <summary>
    /// Deletes a budget.
    /// </summary>
    /// <param name="id">Id of the budget.</param>
    [HttpDelete("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(Guid id, CancellationToken cancellationToken)
    {
        await budgetManager.DeleteAsync(id, cancellationToken);
        return NoContent();
    }
}
