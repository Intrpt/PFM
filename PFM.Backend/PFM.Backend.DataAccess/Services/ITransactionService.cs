using PFM.Backend.Data.Models.Transaction;

namespace PFM.Backend.DataAccess.Services;

/// <summary>
/// Data access for income and expense transactions.
/// </summary>
public interface ITransactionService : IBaseService<TransactionModel>;
