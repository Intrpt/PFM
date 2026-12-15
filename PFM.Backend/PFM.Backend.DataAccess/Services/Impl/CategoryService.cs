using PFM.Backend.Data;
using PFM.Backend.Data.Models.Category;

namespace PFM.Backend.DataAccess.Services.Impl;

/// <inheritdoc cref="ICategoryService" />
public class CategoryService(AppDbContext dbContext) : BaseService<CategoryModel>(dbContext), ICategoryService;
