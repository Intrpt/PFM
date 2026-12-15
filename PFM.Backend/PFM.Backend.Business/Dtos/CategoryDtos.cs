using System.ComponentModel.DataAnnotations;
using PFM.Backend.Data.Models.Category;

namespace PFM.Backend.Business.Dtos;

/// <summary>
/// A category as returned by the API.
/// </summary>
/// <param name="Id">Unique identifier.</param>
/// <param name="Name">Display name, e.g. "Lebensmittel".</param>
/// <param name="Type">Whether transactions in this category count as income or expense.</param>
public sealed record CategoryDto(Guid Id, string Name, CategoryType Type);

/// <summary>
/// Request body for creating a category.
/// </summary>
public sealed record CreateCategoryRequest
{
    /// <summary>
    /// Display name; must be unique (case-insensitive).
    /// </summary>
    [Required]
    [MaxLength(CategoryModel.NameMaxLength)]
    public string Name { get; init; } = string.Empty;

    /// <summary>
    /// Income or Expense. Nullable so that a missing value fails validation instead of silently becoming Income.
    /// </summary>
    [Required]
    public CategoryType? Type { get; init; }
}

/// <summary>
/// Request body for updating a category.
/// </summary>
public sealed record UpdateCategoryRequest
{
    /// <summary>
    /// New display name; must be unique (case-insensitive).
    /// </summary>
    [Required]
    [MaxLength(CategoryModel.NameMaxLength)]
    public string Name { get; init; } = string.Empty;

    /// <summary>
    /// Income or Expense.
    /// </summary>
    [Required]
    public CategoryType? Type { get; init; }
}
