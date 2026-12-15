using Microsoft.EntityFrameworkCore;
using PFM.Backend.Data.Models.Budget;
using PFM.Backend.Data.Models.Category;
using PFM.Backend.Data.Models.Transaction;

namespace PFM.Backend.Data;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<TransactionModel> Transactions => Set<TransactionModel>();
    public DbSet<CategoryModel> Categories => Set<CategoryModel>();
    public DbSet<BudgetModel> Budgets => Set<BudgetModel>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // Picks up every IEntityTypeConfiguration<T> in this assembly (see Configurations/).
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);
    }
}
