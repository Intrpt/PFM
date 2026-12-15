using PFM.Backend.Data;
using PFM.Backend.Data.Models.Transaction;

namespace PFM.Backend.DataAccess.Services.Impl;

/// <inheritdoc cref="ITransactionService" />
public sealed class TransactionService(AppDbContext dbContext) : BaseService<TransactionModel>(dbContext), ITransactionService;
