using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using PFM.Backend.Business.Dtos;
using PFM.Backend.Business.Managers;

namespace PFM.Backend.Api.Controllers;

/// <summary>
/// Create, read, update and delete income and expense categories.
/// </summary>
/// <remarks>
/// Business exceptions thrown by the manager are turned into problem details responses
/// by <see cref="ErrorHandling.BusinessExceptionHandler"/>.
/// </remarks>
[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public sealed class CategoriesController(ICategoryManager categoryManager) : ControllerBase
{
    /// <summary>
    /// Lists all categories.
    /// </summary>
    [HttpGet]
    [ProducesResponseType<IReadOnlyList<CategoryDto>>(StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<CategoryDto>>> GetAll(CancellationToken cancellationToken) =>
        Ok(await categoryManager.GetAllAsync(cancellationToken));

    /// <summary>
    /// Gets one category.
    /// </summary>
    /// <param name="id">Id of the category.</param>
    [HttpGet("{id:guid}")]
    [ProducesResponseType<CategoryDto>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<CategoryDto>> GetById(Guid id, CancellationToken cancellationToken) =>
        await categoryManager.GetByIdAsync(id, cancellationToken);

    /// <summary>
    /// Creates a category.
    /// </summary>
    [HttpPost]
    [ProducesResponseType<CategoryDto>(StatusCodes.Status201Created)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<CategoryDto>> Create(CreateCategoryRequest request,
        CancellationToken cancellationToken)
    {
        var category = await categoryManager.CreateAsync(request, cancellationToken);
        return CreatedAtAction(nameof(GetById), new { id = category.Id }, category);
    }

    /// <summary>
    /// Changes name and type of a category. The type can only change while the category
    /// has no budgets (409 Conflict otherwise).
    /// </summary>
    /// <param name="id">Id of the category.</param>
    [HttpPut("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Update(Guid id, UpdateCategoryRequest request,
        CancellationToken cancellationToken)
    {
        await categoryManager.UpdateAsync(id, request, cancellationToken);
        return NoContent();
    }

    /// <summary>
    /// Deletes a category together with its transactions and budgets. Clients should ask the user to confirm first.
    /// </summary>
    /// <param name="id">Id of the category.</param>
    [HttpDelete("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(Guid id, CancellationToken cancellationToken)
    {
        await categoryManager.DeleteAsync(id, cancellationToken);
        return NoContent();
    }
}
