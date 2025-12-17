using ExpenseTracker.Core.Interfaces.Repositories;
using ExpenseTracker.Core.Interfaces.Services;
using ExpenseTracker.Core.Models;
using ExpenseTracker.Infrastructure.Contexts;
using ExpenseTracker.Infrastructure.Extensions;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace ExpenseTracker.Infrastructure.Repositories
{
    public class GenericRepository<TEntity> : IGenericRepository<TEntity> where TEntity : class
    {
        protected readonly ApplicationDbContext _context;
        protected readonly DbSet<TEntity> _dbSet;
        protected readonly ISessionStorageService _sessionStorageService;

        public GenericRepository(
            ApplicationDbContext context,
            ISessionStorageService sessionStorageService
            )
        {
            _context = context;
            _dbSet = _context.Set<TEntity>();
            _sessionStorageService = sessionStorageService;
        }

        public IQueryable<TEntity> Include(params Expression<Func<TEntity, object>>[] includes)
        {
            IQueryable<TEntity> query = _dbSet;

            foreach (var include in includes)
            {
                query = query.Include(include);
            }

            return query;
        }

        public virtual async Task<PagedResult<TEntity>> GetAllAsync(
            Expression<Func<TEntity, bool>> filter,
            Func<IQueryable<TEntity>, IOrderedQueryable<TEntity>> orderBy,
            int? pageNumber = null,
            int? pageSize = null,
            bool asNoTracking = true
            )
        {
            if (pageNumber <= 0 || pageSize <= 0)
            {
                throw new ArgumentException("Page number and page size must be greater than zero.");
            }

            var query = asNoTracking ? _dbSet.AsNoTracking() : _dbSet.AsQueryable();

            query = query.ApplyAccessControl(_sessionStorageService);

            if (filter != null)
            {
                query = query.Where(filter);
            }

            if (orderBy != null)
            {
                query = orderBy(query);
            }

            if (pageNumber.HasValue && pageSize.HasValue)
            {
                return await query.GetPageAsync(pageNumber.Value, pageSize.Value);
            }

            var result = new PagedResult<TEntity>
            {
                Results = await query.ToListAsync(),
                CurrentPage = 1,
                PageSize = query.Count(),
                RowCount = query.Count(),
                PageCount = 1
            };

            return result;
        }

        public virtual async Task<TEntity> GetByIdAsync(Guid id, bool asNoTracking = true)
        {
            var query = asNoTracking ? _dbSet.AsNoTracking() : _dbSet.AsQueryable();

            return await query
                .ApplyAccessControl(_sessionStorageService)
                .FirstOrDefaultAsync(e => EF.Property<Guid>(e, "Id") == id);
        }

        public virtual async Task<TEntity> CreateAsync(TEntity entity)
        {
            await _dbSet.AddAsync(entity);
            return entity;
        }

        public virtual async Task DeleteAsync(Guid id)
        {
            var entityToDelete = await GetByIdAsync(id, asNoTracking: false);
            if (entityToDelete == null)
                throw new ApplicationException($"Cannot delete entity with Id {id} - it was not found");

            _dbSet.Remove(entityToDelete);
        }

        public virtual void Update(TEntity entityToUpdate)
        {
            _context.Entry(entityToUpdate).State = EntityState.Modified;
        }

        public virtual void Patch(TEntity entityToPatch, params Expression<Func<TEntity, object>>[] updatedProperties)
        {
            _context.Attach(entityToPatch);

            foreach (var property in updatedProperties)
            {
                _context.Entry(entityToPatch).Property(property).IsModified = true;
            }
        }

        public virtual void Delete(TEntity entityToDelete)
        {
            if (entityToDelete == null)
            {
                throw new ArgumentNullException(nameof(entityToDelete), "Cannot delete a null entity.");
            }

            if (_context.Entry(entityToDelete).State == EntityState.Detached)
            {
                _dbSet.Attach(entityToDelete);
            }

            _dbSet.Remove(entityToDelete);
        }

        public virtual async Task SaveAsync()
        {
            await _context.SaveChangesAsync();
        }
    }
}
