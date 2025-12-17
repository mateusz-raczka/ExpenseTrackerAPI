using ExpenseTracker.Core.Entities;
using System.Linq.Expressions;

namespace ExpenseTracker.Core.Interfaces.Services
{
    public interface IPeriodTypeService
    {
        Task<IEnumerable<PeriodType>> GetAllPeriodTypesAsync(
            Expression<Func<PeriodType, bool>>? filter,
            Func<IQueryable<PeriodType>, IOrderedQueryable<PeriodType>> orderBy,
            int? pageNumber = null,
            int? pageSize = null
        );
    }
}
