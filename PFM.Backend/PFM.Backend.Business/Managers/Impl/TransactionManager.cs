using Microsoft.EntityFrameworkCore;
using PFM.Backend.Business.Common;
using PFM.Backend.Business.Dtos;
using PFM.Backend.Business.Exceptions;
using PFM.Backend.Data.Models.Category;
using PFM.Backend.Data.Models.Transaction;
using PFM.Backend.DataAccess.Services;

namespace PFM.Backend.Business.Managers.Impl;

/// <inheritdoc />
public sealed class TransactionManager(
    ITransactionService transactionService,
    ICategoryService categoryService) : ITransactionManager
{
    private const string EntityName = "Transaction";

    /// <inheritdoc />
    public async Task<IReadOnlyList<TransactionDto>> GetAllAsync(TransactionFilter filter,
        CancellationToken cancellationToken = default)
    {
        var period = DatePeriod.CreateOptional(filter.Year, filter.Month);

        var query = transactionService.Select(null, t => t.Category).AsNoTracking();

        if (period is { } p)
        {
            query = query.Where(t => t.Date >= p.Start && t.Date < p.End);
        }

        if (filter.CategoryId is { } categoryId)
        {
            query = query.Where(t => t.CategoryId == categoryId);
        }

        if (!string.IsNullOrWhiteSpace(filter.Name))
        {
            var pattern = $"%{filter.Name.Trim()}%";
            query = query.Where(t => EF.Functions.Like(t.Name, pattern));
        }
        
        var transactions = await query
            .OrderByDescending(t => t.Date)
            .ThenByDescending(t => t.CreatedAtUtc)
            .ToListAsync(cancellationToken);

        return transactions.Select(t => t.ToDto()).ToList();
    }

    /// <inheritdoc />
    public async Task<TransactionDto> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var transaction = await transactionService.Select(t => t.Id == id, t => t.Category)
                              .AsNoTracking()
                              .FirstOrDefaultAsync(cancellationToken)
                          ?? throw NotFoundException.For(EntityName, id);

        return transaction.ToDto();
    }

    /// <inheritdoc />
    public async Task<TransactionDto> CreateAsync(CreateTransactionRequest request,
        CancellationToken cancellationToken = default)
    {
        // [Required] on the request guarantees that CategoryId and Date have values.
        var category = await GetCategoryOrThrowAsync(request.CategoryId!.Value, cancellationToken);

        var transaction = new TransactionModel
        {
            Name = request.Name.Trim(),
            Date = request.Date!.Value,
            CategoryId = category.Id,
            Category = category,
            Amount = request.Amount
        };

        await transactionService.InsertAsync(transaction, cancellationToken);
        return transaction.ToDto();
    }

    /// <inheritdoc />
    public async Task UpdateAsync(Guid id, UpdateTransactionRequest request,
        CancellationToken cancellationToken = default)
    {
        // Tracked (FindAsync), so UpdateAsync only writes the columns that really changed.
        var transaction = await transactionService.FindAsync(id, cancellationToken)
                          ?? throw NotFoundException.For(EntityName, id);

        // [Required] on the request guarantees that CategoryId and Date have values.
        var category = await GetCategoryOrThrowAsync(request.CategoryId!.Value, cancellationToken);

        transaction.Name = request.Name.Trim();
        transaction.Date = request.Date!.Value;
        transaction.CategoryId = category.Id;
        transaction.Category = category; // keep navigation and foreign key in sync
        transaction.Amount = request.Amount;

        await transactionService.UpdateAsync(transaction, cancellationToken);
    }

    /// <inheritdoc />
    public async Task DeleteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var deleted = await transactionService.DeleteAsync(id, cancellationToken);
        if (!deleted)
        {
            throw NotFoundException.For(EntityName, id);
        }
    }

    /// <summary>
    /// Loads the category of a transaction. A missing category is a client error (400, see
    /// <see cref="InvalidReferenceException"/>), not a 404, because the URL itself was valid. The category is tracked, because it is assigned as the
    /// navigation of a transaction that is inserted or updated afterwards.
    /// </summary>
    private async Task<CategoryModel> GetCategoryOrThrowAsync(Guid categoryId, CancellationToken cancellationToken) =>
        await categoryService.FindAsync(categoryId, cancellationToken)
        ?? throw new InvalidReferenceException(nameof(CreateTransactionRequest.CategoryId), "Category", categoryId);
}
