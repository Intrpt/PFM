using PFM.Backend.Business.Dtos;

namespace PFM.Backend.Business.Managers;

/// <summary>
/// Use cases for income and expense transactions.
/// </summary>
public interface ITransactionManager
{
    /// <summary>
    /// Lists transactions matching the filter, newest first.
    /// </summary>
    /// <exception cref="Exceptions.InvalidPeriodException">Month is set without year, or a value is out of range.</exception>
    Task<IReadOnlyList<TransactionDto>> GetAllAsync(TransactionFilter filter, CancellationToken cancellationToken = default);

    /// <summary>
    /// Gets one transaction.
    /// </summary>
    /// <exception cref="Exceptions.NotFoundException">The transaction does not exist.</exception>
    Task<TransactionDto> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);

    /// <summary>
    /// Creates a transaction.
    /// </summary>
    /// <exception cref="Exceptions.InvalidReferenceException">The category does not exist.</exception>
    Task<TransactionDto> CreateAsync(CreateTransactionRequest request, CancellationToken cancellationToken = default);

    /// <summary>
    /// Replaces all fields of a transaction.
    /// </summary>
    /// <exception cref="Exceptions.NotFoundException">The transaction does not exist.</exception>
    /// <exception cref="Exceptions.InvalidReferenceException">The category does not exist.</exception>
    Task UpdateAsync(Guid id, UpdateTransactionRequest request, CancellationToken cancellationToken = default);

    /// <summary>
    /// Deletes a transaction.
    /// </summary>
    /// <exception cref="Exceptions.NotFoundException">The transaction does not exist.</exception>
    Task DeleteAsync(Guid id, CancellationToken cancellationToken = default);
}
