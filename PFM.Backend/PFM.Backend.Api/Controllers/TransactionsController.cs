using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using PFM.Backend.Business.Dtos;
using PFM.Backend.Business.Managers;

namespace PFM.Backend.Api.Controllers;

/// <summary>
/// Create, read, update and delete income and expense transactions.
/// </summary>
/// <remarks>
/// Business exceptions thrown by the manager are turned into problem details responses
/// by <see cref="ErrorHandling.BusinessExceptionHandler"/>.
/// </remarks>
[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public sealed class TransactionsController(ITransactionManager transactionManager) : ControllerBase
{
    /// <summary>
    /// Lists transactions, newest first. Filter a month with <c>year</c> and <c>month</c>, e.g. 2025 and 3,
    /// or a whole year with <c>year</c> alone, and/or by <c>categoryId</c> and <c>name</c> (substring match).
    /// </summary>
    [HttpGet]
    [ProducesResponseType<IReadOnlyList<TransactionDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<IReadOnlyList<TransactionDto>>> GetAll([FromQuery] TransactionFilter filter,
        CancellationToken cancellationToken) =>
        Ok(await transactionManager.GetAllAsync(filter, cancellationToken));

    /// <summary>
    /// Gets one transaction.
    /// </summary>
    /// <param name="id">Id of the transaction.</param>
    [HttpGet("{id:guid}")]
    [ProducesResponseType<TransactionDto>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<TransactionDto>> GetById(Guid id, CancellationToken cancellationToken) =>
        await transactionManager.GetByIdAsync(id, cancellationToken);

    /// <summary>
    /// Creates a transaction. Whether it is income or expense follows from its category.
    /// </summary>
    [HttpPost]
    [ProducesResponseType<TransactionDto>(StatusCodes.Status201Created)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<TransactionDto>> Create(CreateTransactionRequest request,
        CancellationToken cancellationToken)
    {
        var transaction = await transactionManager.CreateAsync(request, cancellationToken);
        return CreatedAtAction(nameof(GetById), new { id = transaction.Id }, transaction);
    }

    /// <summary>
    /// Replaces all fields of a transaction.
    /// </summary>
    /// <param name="id">Id of the transaction.</param>
    [HttpPut("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Update(Guid id, UpdateTransactionRequest request,
        CancellationToken cancellationToken)
    {
        await transactionManager.UpdateAsync(id, request, cancellationToken);
        return NoContent();
    }

    /// <summary>
    /// Deletes a transaction.
    /// </summary>
    /// <param name="id">Id of the transaction.</param>
    [HttpDelete("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(Guid id, CancellationToken cancellationToken)
    {
        await transactionManager.DeleteAsync(id, cancellationToken);
        return NoContent();
    }
}
