using ExpenseTracker.Core.Entities;
using System.Linq.Expressions;

namespace ExpenseTracker.Core.Interfaces.Services
{
    public interface ITransactionMethodService
    {
        Task<IEnumerable<TransactionMethod>> GetAllTransactionMethodsAsync(
            Expression<Func<TransactionMethod, bool>> filter,
            Func<IQueryable<TransactionMethod>, IOrderedQueryable<TransactionMethod>> orderBy,
            int? pageNumber = null,
            int? pageSize = null
        );

        Task<TransactionMethod?> GetTransactionMethodByIdAsync(Guid id);

        Task<TransactionMethod> AddTransactionMethodAsync(TransactionMethod method);

        Task UpdateTransactionMethodAsync(TransactionMethod method, Guid id);

        Task DeleteTransactionMethodAsync(Guid id);

        Task SaveAsync();
    }
}
