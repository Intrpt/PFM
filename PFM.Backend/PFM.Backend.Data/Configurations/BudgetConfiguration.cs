using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PFM.Backend.Data.Models.Budget;

namespace PFM.Backend.Data.Configurations;

public class BudgetConfiguration : BaseModelConfiguration<BudgetModel>
{
    public override void Configure(EntityTypeBuilder<BudgetModel> builder)
    {
        base.Configure(builder);

        builder.ToTable("Budgets", t =>
        {
            t.HasCheckConstraint("CK_Budgets_Month", "\"Month\" BETWEEN 1 AND 12");

            // Limits are always positive. The decimal is stored as TEXT, so cast it: as text, '0.0' > '0' is true.
            t.HasCheckConstraint("CK_Budgets_Amount", "CAST(\"Amount\" AS REAL) > 0");
        });

        // Cascade: a budget makes no sense without its category.
        builder.HasOne(b => b.Category)
            .WithMany()
            .HasForeignKey(b => b.CategoryId)
            .OnDelete(DeleteBehavior.Cascade);

        // At most one budget per category and month.
        builder.HasIndex(b => new { b.CategoryId, b.Year, b.Month })
            .IsUnique();

        // Computed helpers, no columns.
        builder.Ignore(b => b.PeriodStart);
        builder.Ignore(b => b.PeriodEnd);

        builder.Property(b => b.Limit)
            .HasColumnName("Amount")
            .HasPrecision(19, 4);
    }
}
