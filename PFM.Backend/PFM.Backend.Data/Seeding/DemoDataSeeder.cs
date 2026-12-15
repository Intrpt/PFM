using Microsoft.EntityFrameworkCore;
using PFM.Backend.Data.Models.Budget;
using PFM.Backend.Data.Models.Category;
using PFM.Backend.Data.Models.Transaction;

namespace PFM.Backend.Data.Seeding;

/// <summary>
/// Fills an empty database with demo data: categories, a monthly "Shopping" budget and transactions
/// spread over the current month and the four months before it.
/// Used with <c>UseSeeding</c>/<c>UseAsyncSeeding</c>, which EF Core runs on <c>Migrate</c>/<c>EnsureCreated</c>.
/// Does nothing if any category exists, so it runs only once and never touches real data.
/// </summary>
public static class DemoDataSeeder
{
    private const int MonthCount = 5;
    private const decimal ShoppingBudget = 250m;

    public static void Seed(DbContext context, bool _)
    {
        if (context.Set<CategoryModel>().Any())
            return;

        AddDemoData(context, DateOnly.FromDateTime(DateTime.Today));
        context.SaveChanges();
    }

    public static async Task SeedAsync(DbContext context, bool _, CancellationToken cancellationToken)
    {
        if (await context.Set<CategoryModel>().AnyAsync(cancellationToken))
            return;

        AddDemoData(context, DateOnly.FromDateTime(DateTime.Today));
        await context.SaveChangesAsync(cancellationToken);
    }

    private static void AddDemoData(DbContext context, DateOnly today)
    {
        var salary = Category("Salary", CategoryType.Income);
        var rent = Category("Rent", CategoryType.Expense);
        var groceries = Category("Groceries", CategoryType.Expense);
        var shopping = Category("Shopping", CategoryType.Expense);
        var leisure = Category("Leisure", CategoryType.Expense);
        context.Set<CategoryModel>().AddRange(salary, rent, groceries, shopping, leisure);

        // Fixed seed: the same demo data on every fresh database (relative to today).
        var random = new Random(42);
        var currentMonth = new DateOnly(today.Year, today.Month, 1);

        for (var offset = MonthCount - 1; offset >= 0; offset--)
        {
            var month = currentMonth.AddMonths(-offset);

            context.Set<BudgetModel>().Add(new BudgetModel
            {
                Category = shopping,
                Year = month.Year,
                Month = month.Month,
                Limit = ShoppingBudget,
            });

            var transactions = new List<TransactionModel>
            {
                Transaction("Salary", salary, month, 1, 3200m),
                Transaction("Rent", rent, month, 3, 950m),
            };

            string[] groceryShops = ["REWE", "Aldi", "Lidl", "Edeka", "Market"];
            for (var i = 0; i < 8; i++)
                transactions.Add(Transaction(Pick(random, groceryShops), groceries, month,
                    RandomDay(random, month), RandomAmount(random, 15, 95)));

            string[] shoppingItems = ["Zalando", "Amazon", "MediaMarkt", "H&M", "IKEA", "Decathlon"];
            var shoppingCount = random.Next(3, 6);
            for (var i = 0; i < shoppingCount; i++)
                transactions.Add(Transaction(Pick(random, shoppingItems), shopping, month,
                    RandomDay(random, month), RandomAmount(random, 20, 110)));

            string[] leisureItems = ["Cinema", "Restaurant", "Fitness Studio", "Concert", "Bar"];
            for (var i = 0; i < 4; i++)
                transactions.Add(Transaction(Pick(random, leisureItems), leisure, month,
                    RandomDay(random, month), RandomAmount(random, 10, 70)));

            // No bookings in the future.
            context.Set<TransactionModel>().AddRange(transactions.Where(t => t.Date <= today));
        }
    }

    private static CategoryModel Category(string name, CategoryType type) => new() { Name = name, Type = type };

    private static TransactionModel Transaction(string name, CategoryModel category, DateOnly month, int day,
        decimal amount) => new()
    {
        Name = name,
        Category = category,
        Date = month.AddDays(day - 1),
        Amount = amount,
    };

    private static string Pick(Random random, string[] items) => items[random.Next(items.Length)];

    private static int RandomDay(Random random, DateOnly month) =>
        random.Next(1, DateTime.DaysInMonth(month.Year, month.Month) + 1);

    /// <summary>Random amount in [min, max) EUR with cents.</summary>
    private static decimal RandomAmount(Random random, int min, int max) =>
        random.Next(min * 100, max * 100) / 100m;
}
