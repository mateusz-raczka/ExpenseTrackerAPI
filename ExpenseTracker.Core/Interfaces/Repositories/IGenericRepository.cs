using ExpenseTracker.Core.Models;
using System.Linq.Expressions;

namespace ExpenseTracker.Core.Interfaces.Repositories
{
    public interface IGenericRepository<TEntity> where TEntity : class
    {
        Task<PagedResult<TEntity>> GetAllAsync(
            Expression<Func<TEntity, bool>> filter,
            Func<IQueryable<TEntity>, IOrderedQueryable<TEntity>> orderBy,
            int? pageNumber = null,
            int? pageSize = null,
            bool asNoTracking = true
            );

        Task<TEntity> GetByIdAsync(Guid id, bool asNoTracking = true);

        Task<TEntity> CreateAsync(TEntity entity);

        Task DeleteAsync(Guid id);

        void Delete(TEntity entityToDelete);

        void Update(TEntity entityToUpdate);

        void Patch(TEntity entityToPatch, params Expression<Func<TEntity, object>>[] updatedProperties);

        Task SaveAsync();
    }
}
