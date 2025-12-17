using ExpenseTracker.Core.Entities;
using ExpenseTracker.Core.Interfaces.Repositories;
using ExpenseTracker.Core.Interfaces.Services;
using System.Linq.Expressions;

namespace ExpenseTracker.Application.Services
{
    public class PeriodTypeService : IPeriodTypeService
    {
        private readonly IGenericRepository<PeriodType> _periodTypeRepository;

        public PeriodTypeService(IGenericRepository<PeriodType> periodTypeRepository)
        {
            _periodTypeRepository = periodTypeRepository ?? throw new ArgumentNullException(nameof(periodTypeRepository));
        }

        public async Task<IEnumerable<PeriodType>> GetAllPeriodTypesAsync(
            Expression<Func<PeriodType, bool>>? filter,
            Func<IQueryable<PeriodType>, IOrderedQueryable<PeriodType>> orderBy,
            int? pageNumber = null,
            int? pageSize = null
        )
        {
            var result = await _periodTypeRepository.GetAllAsync(filter, orderBy, pageNumber, pageSize);
            return result.Results;
        }
    }
}
