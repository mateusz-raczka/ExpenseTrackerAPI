using ExpenseTracker.Core.Entities;
using ExpenseTracker.Core.Interfaces.Repositories;
using ExpenseTracker.Core.Interfaces.Services;
using System.Linq.Expressions;

namespace ExpenseTracker.Application.Services
{
    public class CategoryService : ICategoryService
    {
        private readonly IGenericRepository<Category> _categoryRepository;

        public CategoryService(IGenericRepository<Category> categoryRepository)
        {
            _categoryRepository = categoryRepository ?? throw new ArgumentNullException(nameof(categoryRepository));
        }

        public async Task<IEnumerable<Category>> GetAllCategoriesAsync(
            Expression<Func<Category, bool>> filter,
            Func<IQueryable<Category>, IOrderedQueryable<Category>> orderBy,
            int? pageNumber = null,
            int? pageSize = null
        )
        {
            var categoryPagedResult = await _categoryRepository.GetAllAsync(filter, orderBy, pageNumber, pageSize);
            return categoryPagedResult.Results;
        }

        public async Task<Category?> GetCategoryByIdAsync(Guid id)
        {
            return await _categoryRepository.GetByIdAsync(id);
        }

        public async Task<Category> AddCategoryAsync(Category category)
        {
            if (category == null)
            {
                throw new ApplicationException("Failed to create - category is null");
            }

            var createdCategory = await _categoryRepository.CreateAsync(category);

            return createdCategory;
        }

        public async Task UpdateCategoryAsync(Category category, Guid id)
        {
            if (category == null)
            {
                throw new ApplicationException("Failed to update category - didn't provide category object");
            }

            var categoryToUpdate = await _categoryRepository.GetByIdAsync(id);

            if(categoryToUpdate == null)
            {
                throw new ApplicationException("Failed to update category - category does not exist");
            }

            categoryToUpdate.Name = category.Name;
            categoryToUpdate.IconId = category.IconId;

            _categoryRepository.Update(categoryToUpdate);
        }

        public async Task DeleteCategoryAsync(Guid id)
        {
            var category = await _categoryRepository.GetByIdAsync(id);

            if (category == null)
            {
                throw new ApplicationException($"Failed to delete - category with Id {id} was not found");
            }

            _categoryRepository.Delete(category);
        }

        public async Task SaveAsync()
        {
            await _categoryRepository.SaveAsync();
        }
    }
}
