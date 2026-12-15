using PFM.Backend.Business.Dtos;

namespace PFM.Backend.Business.Managers;

/// <summary>
/// Use cases for income and expense categories.
/// </summary>
public interface ICategoryManager
{
    /// <summary>
    /// Lists all categories, income first, then by name.
    /// </summary>
    Task<IReadOnlyList<CategoryDto>> GetAllAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// Gets one category.
    /// </summary>
    /// <exception cref="Exceptions.NotFoundException">The category does not exist.</exception>
    Task<CategoryDto> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);

    /// <summary>
    /// Creates a category.
    /// </summary>
    /// <exception cref="Exceptions.ConflictException">The name is already in use.</exception>
    Task<CategoryDto> CreateAsync(CreateCategoryRequest request, CancellationToken cancellationToken = default);

    /// <summary>
    /// Changes name and type of a category.
    /// </summary>
    /// <exception cref="Exceptions.NotFoundException">The category does not exist.</exception>
    /// <exception cref="Exceptions.ConflictException">The name is in use, or the type would change while the category has budgets.</exception>
    Task UpdateAsync(Guid id, UpdateCategoryRequest request, CancellationToken cancellationToken = default);

    /// <summary>
    /// Deletes a category together with its transactions and budgets.
    /// </summary>
    /// <exception cref="Exceptions.NotFoundException">The category does not exist.</exception>
    Task DeleteAsync(Guid id, CancellationToken cancellationToken = default);
}
