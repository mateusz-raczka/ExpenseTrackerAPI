using ExpenseTracker.Core.Entities;
using ExpenseTracker.Core.Models;
using System.Linq.Expressions;

namespace ExpenseTracker.Core.Interfaces.Services
{
    public interface ICategoryBudgetService
    {
        Task<IEnumerable<CategoryBudgetCalculated>> GetAllCategoryBudgetsAsync(
            Expression<Func<CategoryBudget, bool>> filter = null,
            Func<IQueryable<CategoryBudget>, IOrderedQueryable<CategoryBudget>> orderBy = null,
            int? pageNumber = null,
            int? pageSize = null
        );

        Task<CategoryBudgetCalculated?> GetCategoryBudgetByIdAsync(Guid id);

        Task<CategoryBudgetCalculated> AddCategoryBudgetAsync(CategoryBudget categoryBudget);

        Task<CategoryBudgetCalculated> UpdateCategoryBudgetAsync(CategoryBudget categoryBudget, Guid id);

        Task DeleteCategoryBudgetAsync(Guid id);

        Task SaveAsync();
    }
}
