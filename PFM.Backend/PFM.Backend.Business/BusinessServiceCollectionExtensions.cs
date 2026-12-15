using Microsoft.Extensions.DependencyInjection;
using PFM.Backend.Business.Managers;
using PFM.Backend.Business.Managers.Impl;
using PFM.Backend.DataAccess.Services;
using PFM.Backend.DataAccess.Services.Impl;

namespace PFM.Backend.Business;

/// <summary>
/// Registers the business layer in the dependency injection container.
/// </summary>
public static class BusinessServiceCollectionExtensions
{
    /// <summary>
    /// Adds the data access services and the managers. All are scoped, i.e. one instance per HTTP request,
    /// matching the lifetime of the <c>AppDbContext</c>.
    /// </summary>
    public static IServiceCollection AddBusiness(this IServiceCollection services)
    {
        // Data access
        services.AddScoped<ICategoryService, CategoryService>();
        services.AddScoped<ITransactionService, TransactionService>();
        services.AddScoped<IBudgetService, BudgetService>();

        // Managers
        services.AddScoped<ICategoryManager, CategoryManager>();
        services.AddScoped<ITransactionManager, TransactionManager>();
        services.AddScoped<IBudgetManager, BudgetManager>();
        services.AddScoped<ISummaryManager, SummaryManager>();

        return services;
    }
}
