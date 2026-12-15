using Microsoft.EntityFrameworkCore;
using PFM.Backend.Business.Dtos;
using PFM.Backend.Business.Exceptions;
using PFM.Backend.Data.Models.Category;
using PFM.Backend.DataAccess.Services;

namespace PFM.Backend.Business.Managers.Impl;

/// <inheritdoc />
public sealed class CategoryManager(
    ICategoryService categoryService,
    IBudgetService budgetService) : ICategoryManager
{
    private const string EntityName = "Category";

    /// <inheritdoc />
    public async Task<IReadOnlyList<CategoryDto>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        var categories = await categoryService.Select()
            .AsNoTracking()
            .OrderBy(c => c.Type)
            .ThenBy(c => c.Name)
            .ToListAsync(cancellationToken);

        return categories.Select(c => c.ToDto()).ToList();
    }

    /// <inheritdoc />
    public async Task<CategoryDto> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var category = await categoryService.Select(c => c.Id == id)
                           .AsNoTracking()
                           .FirstOrDefaultAsync(cancellationToken)
                       ?? throw NotFoundException.For(EntityName, id);

        return category.ToDto();
    }

    /// <inheritdoc />
    public async Task<CategoryDto> CreateAsync(CreateCategoryRequest request,
        CancellationToken cancellationToken = default)
    {
        var name = request.Name.Trim();
        await EnsureNameIsUniqueAsync(name, excludeId: null, cancellationToken);

        var category = new CategoryModel
        {
            Name = name,
            Type = request.Type!.Value // [Required] guarantees a value
        };

        await categoryService.InsertAsync(category, cancellationToken);
        return category.ToDto();
    }

    /// <inheritdoc />
    public async Task UpdateAsync(Guid id, UpdateCategoryRequest request,
        CancellationToken cancellationToken = default)
    {
        // Tracked (FindAsync), so UpdateAsync only writes the columns that really changed.
        var category = await categoryService.FindAsync(id, cancellationToken)
                       ?? throw NotFoundException.For(EntityName, id);

        var name = request.Name.Trim();
        var newType = request.Type!.Value; // [Required] guarantees a value

        await EnsureNameIsUniqueAsync(name, excludeId: id, cancellationToken);

        if (category.Type != newType)
        {
            await EnsureTypeCanChangeAsync(category, cancellationToken);
        }

        category.Name = name;
        category.Type = newType;

        await categoryService.UpdateAsync(category, cancellationToken);
    }

    /// <inheritdoc />
    public async Task DeleteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        // Transactions and budgets of the category are removed by the database (cascade delete).
        // The frontend asks the user to confirm this first.
        var deleted = await categoryService.DeleteAsync(id, cancellationToken);
        if (!deleted)
        {
            throw NotFoundException.For(EntityName, id);
        }
    }

    /// <summary>
    /// Throws when the category has budgets: budgets are only allowed for expense categories, so changing
    /// the type would leave them on an income category. Transactions do not block the change; they simply
    /// count as the new type from then on, also in past months.
    /// </summary>
    private async Task EnsureTypeCanChangeAsync(CategoryModel category, CancellationToken cancellationToken)
    {
        var budgetCount = await budgetService.Select(b => b.CategoryId == category.Id)
            .AsNoTracking()
            .CountAsync(cancellationToken);

        if (budgetCount > 0)
        {
            throw new ConflictException(
                $"The type of category '{category.Name}' cannot be changed because it still has " +
                $"{budgetCount} budget(s). Delete its budgets first.");
        }
    }

    /// <summary>
    /// Throws when another category already uses the name. Compares case-insensitively,
    /// which is fine in memory because there are only a few categories.
    /// </summary>
    /// <remarks>
    /// The database also has a unique index on the name, but this check is still needed:
    /// SQLite compares case-sensitively by default, so the index would allow "Groceries" and
    /// "groceries". The index alone would also only fail on save with a DbUpdateException (500);
    /// this check returns a clear 409 instead. The index remains the safety net when two
    /// requests pass this check at the same time.
    /// </remarks>
    private async Task EnsureNameIsUniqueAsync(string name, Guid? excludeId, CancellationToken cancellationToken)
    {
        var existing = await categoryService.Select()
            .AsNoTracking()
            .Select(c => new { c.Id, c.Name })
            .ToListAsync(cancellationToken);

        var isDuplicate = existing.Any(c =>
            c.Id != excludeId && string.Equals(c.Name, name, StringComparison.OrdinalIgnoreCase));

        if (isDuplicate)
        {
            throw new ConflictException($"A category named '{name}' already exists.");
        }
    }
}
