using System.ComponentModel.DataAnnotations;
using PFM.Backend.Data.Models.Category;
using PFM.Backend.Data.Models.Transaction;

namespace PFM.Backend.Business.Dtos;

/// <summary>
/// A transaction as returned by the API.
/// </summary>
/// <param name="Id">Unique identifier.</param>
/// <param name="Name">Description, e.g. "Mittag im Café".</param>
/// <param name="Date">Booking date.</param>
/// <param name="Amount">Amount in EUR, always positive; <paramref name="Type"/> tells whether it is income or expense.</param>
/// <param name="CategoryId">Id of the category.</param>
/// <param name="CategoryName">Name of the category.</param>
/// <param name="Type">Income or Expense, taken from the category.</param>
public sealed record TransactionDto(
    Guid Id,
    string Name,
    DateOnly Date,
    decimal Amount,
    Guid CategoryId,
    string CategoryName,
    CategoryType Type);

/// <summary>
/// Optional filters for listing transactions. <see cref="Year"/> alone filters a whole year; <see cref="Month"/> requires <see cref="Year"/>.
/// </summary>
/// <param name="Year">Year to show, e.g. 2025.</param>
/// <param name="Month">Month to show, 1 to 12.</param>
/// <param name="CategoryId">Only transactions of this category.</param>
/// <param name="Name">Search string to filter transactions by name.</param>
public sealed record TransactionFilter(
    int? Year = null,
    int? Month = null,
    Guid? CategoryId = null,
    string? Name = null);

/// <summary>
/// Request body for creating a transaction.
/// </summary>
public sealed record CreateTransactionRequest
{
    /// <summary>
    /// Description, e.g. "Mittag im Café".
    /// </summary>
    [Required]
    [MaxLength(TransactionModel.NameMaxLength)]
    public string Name { get; init; } = string.Empty;

    /// <summary>
    /// Booking date, e.g. "2025-03-14".
    /// </summary>
    [Required]
    public DateOnly? Date { get; init; }

    /// <summary>
    /// Positive amount in EUR (convert other currencies before sending); whether it is income or expense is decided by the category.
    /// </summary>
    [Range(0.0, double.MaxValue, MinimumIsExclusive = true)]
    public decimal Amount { get; init; }

    /// <summary>
    /// Id of an existing category.
    /// </summary>
    [Required]
    public Guid? CategoryId { get; init; }
}

/// <summary>
/// Request body for updating a transaction. All fields are replaced.
/// </summary>
public sealed record UpdateTransactionRequest
{
    /// <summary>
    /// Description, e.g. "Mittag im Café".
    /// </summary>
    [Required]
    [MaxLength(TransactionModel.NameMaxLength)]
    public string Name { get; init; } = string.Empty;

    /// <summary>
    /// Booking date, e.g. "2025-03-14".
    /// </summary>
    [Required]
    public DateOnly? Date { get; init; }

    /// <summary>
    /// Positive amount in EUR (convert other currencies before sending); whether it is income or expense is decided by the category.
    /// </summary>
    [Range(0.0, double.MaxValue, MinimumIsExclusive = true)]
    public decimal Amount { get; init; }

    /// <summary>
    /// Id of an existing category.
    /// </summary>
    [Required]
    public Guid? CategoryId { get; init; }
}
