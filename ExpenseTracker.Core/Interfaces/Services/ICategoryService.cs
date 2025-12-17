using ExpenseTracker.Core.Entities;
using System.Linq.Expressions;

namespace ExpenseTracker.Core.Interfaces.Services
{
    public interface ICategoryService
    {
        Task<IEnumerable<Category>> GetAllCategoriesAsync(
            Expression<Func<Category, bool>> filter,
            Func<IQueryable<Category>, IOrderedQueryable<Category>> orderBy,
            int? pageNumber = null,
            int? pageSize = null
        );

        Task<Category?> GetCategoryByIdAsync(Guid id);

        Task<Category> AddCategoryAsync(Category category);

        Task UpdateCategoryAsync(Category category, Guid id);

        Task DeleteCategoryAsync(Guid id);

        Task SaveAsync();
    }
}