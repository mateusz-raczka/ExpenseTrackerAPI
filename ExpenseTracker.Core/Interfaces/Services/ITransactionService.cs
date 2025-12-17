using ExpenseTracker.Core.Entities;
using System.Linq.Expressions;

namespace ExpenseTracker.Core.Interfaces.Services
{
    public interface ITransactionService
    {
        Task<IEnumerable<Transaction>> GetAllTransactionsAsync(
            string filter,
            Func<IQueryable<Transaction>, IOrderedQueryable<Transaction>> orderBy,
            int? pageNumber = null,
            int? pageSize = null
        );

        Task<IEnumerable<Transaction>> GetAllExpensesAsync(
           string filter = null,
           Func<IQueryable<Transaction>, IOrderedQueryable<Transaction>> orderBy = null,
           int? pageNumber = null,
           int? pageSize = null
        );

        Task<IEnumerable<Transaction>> GetAllIncomesAsync(
           string filter = null,
           Func<IQueryable<Transaction>, IOrderedQueryable<Transaction>> orderBy = null,
           int? pageNumber = null,
           int? pageSize = null
        );

        Task<Transaction?> GetTransactionByIdAsync(Guid id);
        Task<Transaction> AddTransactionAsync(Transaction transaction);
        Task UpdateTransaction(Transaction transaction, Guid id);
        Task DeleteTransactionAsync(Guid id);
        Task SaveAsync();
    }
}
