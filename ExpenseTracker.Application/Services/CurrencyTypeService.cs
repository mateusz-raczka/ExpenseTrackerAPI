using ExpenseTracker.Core.Entities;
using ExpenseTracker.Core.Interfaces.Repositories;
using ExpenseTracker.Core.Interfaces.Services;
using System.Linq.Expressions;

namespace ExpenseTracker.Application.Services
{
    public class CurrencyTypeService : ICurrencyTypeService
    {
        private readonly IGenericRepository<CurrencyType> _currencyTypeRepository;

        public CurrencyTypeService(IGenericRepository<CurrencyType> currencyTypeRepository)
        {
            _currencyTypeRepository = currencyTypeRepository ?? throw new ArgumentNullException(nameof(currencyTypeRepository));
        }

        public async Task<IEnumerable<CurrencyType>> GetAllCurrencyTypesAsync(
            Expression<Func<CurrencyType, bool>> filter,
            Func<IQueryable<CurrencyType>, IOrderedQueryable<CurrencyType>> orderBy,
            int? pageNumber = null,
            int? pageSize = null)
        {
            var result = await _currencyTypeRepository.GetAllAsync(filter, orderBy, pageNumber, pageSize);
            return result.Results;
        }

        public async Task<CurrencyType> GetCurrencyTypeByIdAsync(Guid id)
        {
            return await _currencyTypeRepository.GetByIdAsync(id);
        }
    }
}
