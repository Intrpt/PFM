using PFM.Backend.Data.Models.Base;

namespace PFM.Backend.Data.Models.Category;

public sealed class CategoryModel: BaseModel
{
    /// <summary>
    /// Maximum length of <see cref="Name"/>.
    /// </summary>
    public const int NameMaxLength = 100;

    /// <summary>
    /// The name of the category (e.g. "Groceries"). Unique.
    /// </summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>
    /// Whether transactions in this category are income or expenses.
    /// </summary>
    public CategoryType Type { get; set; }
}
