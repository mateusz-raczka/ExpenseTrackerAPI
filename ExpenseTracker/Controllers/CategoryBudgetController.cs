using AutoMapper;
using ExpenseTracker.Core.Entities;
using ExpenseTracker.Core.Interfaces.Services;
using ExpenseTracker.DTO.Request;
using ExpenseTracker.DTO.Response;
using Microsoft.AspNetCore.Mvc;

namespace ExpenseTracker.Controllers
{
    [Route("api/[controller]/[action]")]
    [ApiController]
    public class CategoryBudgetController : ControllerBase
    {
        private readonly ICategoryBudgetService _categoryBudgetService;
        private readonly IMapper _mapper;

        public CategoryBudgetController(
            IMapper mapper,
            ICategoryBudgetService categoryBudgetService
        )
        {
            _mapper = mapper;
            _categoryBudgetService = categoryBudgetService;
        }

        [HttpPost]
        public async Task<CategoryBudgetResponse> Add(CategoryBudgetRequest categoryBudgetDto)
        {
            var categoryBudgetDomain = _mapper.Map<CategoryBudget>(categoryBudgetDto);

            var createdCategoryBudgetDomain = await _categoryBudgetService.AddCategoryBudgetAsync(categoryBudgetDomain);
            await _categoryBudgetService.SaveAsync();

            var response = _mapper.Map<CategoryBudgetResponse>(createdCategoryBudgetDomain);

            return response;
        }

        [HttpGet("{id}")]
        public async Task<CategoryBudgetResponse> GetById(Guid id)
        {
            var categoryBudgetDomain = await _categoryBudgetService.GetCategoryBudgetByIdAsync(id);

            var response = _mapper.Map<CategoryBudgetResponse>(categoryBudgetDomain);

            return response;
        }

        [HttpGet]
        public async Task<IEnumerable<CategoryBudgetResponse>> GetAll(
            [FromQuery] string? orderBy = null,
            [FromQuery] int? pageNumber = null,
            [FromQuery] int? pageSize = null
        )
        {
            Func<IQueryable<CategoryBudget>, IOrderedQueryable<CategoryBudget>> orderByFunc = query =>
                orderBy?.ToLower() switch
                {
                    "category" => query.OrderBy(cb => cb.Category.Name),
                    "maxamount" => query.OrderBy(cb => cb.MaxAmount),
                    _ => query.OrderBy(cb => cb.Category.Name)
                };

            var categoryBudgetsDomain = await _categoryBudgetService.GetAllCategoryBudgetsAsync(null, orderByFunc, pageNumber, pageSize);

            var response = _mapper.Map<IEnumerable<CategoryBudgetResponse>>(categoryBudgetsDomain);

            return response;
        }

        [HttpPut("{id:Guid}")]
        public async Task Update([FromBody] CategoryBudgetRequest categoryBudgetDto, Guid id)
        {
            var categoryBudgetDomain = _mapper.Map<CategoryBudget>(categoryBudgetDto);

            await _categoryBudgetService.UpdateCategoryBudgetAsync(categoryBudgetDomain, id);

            await _categoryBudgetService.SaveAsync();
        }

        [HttpDelete("{id}")]
        public async Task Delete(Guid id)
        {
            await _categoryBudgetService.DeleteCategoryBudgetAsync(id);

            await _categoryBudgetService.SaveAsync();
        }
    }
}
