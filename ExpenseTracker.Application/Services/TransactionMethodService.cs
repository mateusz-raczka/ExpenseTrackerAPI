using ExpenseTracker.Core.Entities;
using ExpenseTracker.Core.Interfaces.Repositories;
using ExpenseTracker.Core.Interfaces.Services;
using System.Linq.Expressions;

namespace ExpenseTracker.Application.Services
{
    public class TransactionMethodService : ITransactionMethodService
    {
        private readonly IGenericRepository<TransactionMethod> _methodRepository;

        public TransactionMethodService(IGenericRepository<TransactionMethod> methodRepository)
        {
            _methodRepository = methodRepository ?? throw new ArgumentNullException(nameof(methodRepository));
        }

        public async Task<IEnumerable<TransactionMethod>> GetAllTransactionMethodsAsync(
            Expression<Func<TransactionMethod, bool>> filter,
            Func<IQueryable<TransactionMethod>, IOrderedQueryable<TransactionMethod>> orderBy,
            int? pageNumber = null,
            int? pageSize = null
        )
        {
            var methodPagedResult = await _methodRepository.GetAllAsync(filter, orderBy, pageNumber, pageSize);
            return methodPagedResult.Results;
        }

        public async Task<TransactionMethod?> GetTransactionMethodByIdAsync(Guid id)
        {
            return await _methodRepository.GetByIdAsync(id);
        }

        public async Task<TransactionMethod> AddTransactionMethodAsync(TransactionMethod method)
        {
            if (method == null)
            {
                throw new ApplicationException("Failed to create - transaction method is null");
            }

            var createdMethod = await _methodRepository.CreateAsync(method);
            return createdMethod;
        }

        public async Task UpdateTransactionMethodAsync(TransactionMethod method, Guid id)
        {
            if (method == null)
            {
                throw new ApplicationException("Failed to update transaction method - didn't provide transaction method object");
            }

            var methodToUpdate = await _methodRepository.GetByIdAsync(id);
            if (methodToUpdate == null)
            {
                throw new ApplicationException("Failed to update method - method does not exist");
            }

            methodToUpdate.Name = method.Name;

            _methodRepository.Update(methodToUpdate);
        }

        public async Task DeleteTransactionMethodAsync(Guid id)
        {
            var method = await _methodRepository.GetByIdAsync(id);
            if (method == null)
            {
                throw new ApplicationException($"Failed to delete - transaction method with Id {id} was not found");
            }

            _methodRepository.Delete(method);
        }

        public async Task SaveAsync()
        {
            await _methodRepository.SaveAsync();
        }
    }
}
