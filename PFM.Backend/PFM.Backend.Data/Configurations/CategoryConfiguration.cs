using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PFM.Backend.Data.Models.Category;

namespace PFM.Backend.Data.Configurations;

public class CategoryConfiguration : BaseModelConfiguration<CategoryModel>
{
    public override void Configure(EntityTypeBuilder<CategoryModel> builder)
    {
        base.Configure(builder);

        builder.ToTable("Categories");

        builder.Property(c => c.Name)
            .HasMaxLength(CategoryModel.NameMaxLength);

        builder.HasIndex(c => c.Name)
            .IsUnique();

        // Store the enum as text ("Income"/"Expense") instead of 0/1: readable in the DB
        // and safe if the enum members are ever reordered.
        builder.Property(c => c.Type)
            .HasConversion<string>()
            .HasMaxLength(20);
    }
}
