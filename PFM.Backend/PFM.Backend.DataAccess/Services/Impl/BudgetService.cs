using PFM.Backend.Data;
using PFM.Backend.Data.Models.Budget;

namespace PFM.Backend.DataAccess.Services.Impl;

/// <inheritdoc cref="IBudgetService" />
public class BudgetService(AppDbContext dbContext) : BaseService<BudgetModel>(dbContext), IBudgetService;
