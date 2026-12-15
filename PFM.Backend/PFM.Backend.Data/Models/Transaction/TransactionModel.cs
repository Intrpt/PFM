using PFM.Backend.Data.Models.Base;
using PFM.Backend.Data.Models.Category;

namespace PFM.Backend.Data.Models.Transaction;

public sealed class TransactionModel: BaseModel
{
    /// <summary>
    /// Maximum length of <see cref="Name"/>.
    /// </summary>
    public const int NameMaxLength = 200;

    /// <summary>
    /// The name of the transaction (e.g. "Groceries")
    /// </summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>
    /// The day the transaction happened (booking date).
    /// Used for monthly reports and budgets; unlike <see cref="BaseModel.CreatedAtUtc"/>
    /// it stays correct when a transaction is entered later.
    /// </summary>
    public DateOnly Date { get; set; }

    public Guid CategoryId { get; set; }
    public CategoryModel Category { get; set; } = null!;

    /// <summary>
    /// The amount in EUR. Always positive; income or expense follows from the category type.
    /// </summary>
    public decimal Amount { get; set; }
}
