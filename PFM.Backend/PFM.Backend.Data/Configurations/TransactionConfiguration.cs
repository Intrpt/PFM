using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PFM.Backend.Data.Models.Transaction;

namespace PFM.Backend.Data.Configurations;

public class TransactionConfiguration : BaseModelConfiguration<TransactionModel>
{
    public override void Configure(EntityTypeBuilder<TransactionModel> builder)
    {
        base.Configure(builder);

        // Amounts are always positive; income or expense follows from the category type.
        // The decimal is stored as TEXT, so cast it: as text, '0.0' > '0' is true.
        builder.ToTable("Transactions", t =>
            t.HasCheckConstraint("CK_Transactions_Amount", "CAST(\"Amount\" AS REAL) > 0"));

        builder.Property(t => t.Name)
            .HasMaxLength(TransactionModel.NameMaxLength);

        // Cascade: deleting a category deletes its transactions (the frontend asks the user to confirm).
        builder.HasOne(t => t.Category)
            .WithMany()
            .HasForeignKey(t => t.CategoryId)
            .OnDelete(DeleteBehavior.Cascade);

        // Speeds up "transactions of category X in month Y" (budgets, monthly report).
        builder.HasIndex(t => new { t.CategoryId, t.Date });

        // Speeds up "all transactions in month Y" (month filter without category, monthly summary);
        // the index above can't serve it because it starts with CategoryId.
        builder.HasIndex(t => t.Date);

        // SQLite has no decimal type; EF stores it as TEXT (exact) and handles comparisons/sums itself.
        // Precision is ignored by SQLite but documents intent and carries over if you switch providers.
        builder.Property(t => t.Amount)
            .HasPrecision(19, 4);
    }
}
