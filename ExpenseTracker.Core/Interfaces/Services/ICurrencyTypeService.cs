using ExpenseTracker.Core.Entities;
using System.Linq.Expressions;

namespace ExpenseTracker.Core.Interfaces.Services
{
    public interface ICurrencyTypeService
    {
        Task<IEnumerable<CurrencyType>> GetAllCurrencyTypesAsync(
            Expression<Func<CurrencyType, bool>> filter,
            Func<IQueryable<CurrencyType>, IOrderedQueryable<CurrencyType>> orderBy,
            int? pageNumber = null,
            int? pageSize = null
        );
        Task<CurrencyType> GetCurrencyTypeByIdAsync(Guid id);
    }
}
