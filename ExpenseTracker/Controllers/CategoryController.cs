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
    public class CategoryController : ControllerBase
    {
        private readonly ICategoryService _categoryService;
        private readonly IMapper _mapper;

        public CategoryController(
            IMapper mapper,
            ICategoryService categoryService
        )
        {
            _mapper = mapper;
            _categoryService = categoryService;
        }

        [HttpPost]
        public async Task<CategoryResponse> Add(CategoryRequest categoryDto)
        {
            var categoryDomain = _mapper.Map<Category>(categoryDto);

            var createdCategoryDomain = await _categoryService.AddCategoryAsync(categoryDomain);
            await _categoryService.SaveAsync();

            var response = _mapper.Map<CategoryResponse>(createdCategoryDomain);

            return response;
        }

        [HttpGet("{id}")]
        public async Task<CategoryResponse> GetById(Guid id)
        {
            var categoryDomain = await _categoryService.GetCategoryByIdAsync(id);

            var response = _mapper.Map<CategoryResponse>(categoryDomain);

            return response;
        }

        [HttpGet]
        public async Task<IEnumerable<CategoryResponse>> GetAll(
            [FromQuery] string? orderBy = null,
            [FromQuery] bool? descending = null,
            [FromQuery] int? pageNumber = null,
            [FromQuery] int? pageSize = null
        )
        {
            Func<IQueryable<Category>, IOrderedQueryable<Category>> orderByFunc = query =>
                orderBy?.ToLower() switch
                {
                    "name" => descending == true ? query.OrderByDescending(e => e.Name) : query.OrderBy(e => e.Name),
                    "icon" => descending == true ? query.OrderByDescending(e => e.IconId) : query.OrderBy(e => e.IconId),
                    _ => query.OrderBy(c => c.Name)
                };

            var categoriesDomain = await _categoryService.GetAllCategoriesAsync(null, orderByFunc, pageNumber, pageSize);

            var response = _mapper.Map<IEnumerable<CategoryResponse>>(categoriesDomain);

            return response;
        }

        [HttpPut("{id:Guid}")]
        public async Task Update([FromBody] CategoryRequest categoryDto, Guid id)
        {
            var categoryDomain = _mapper.Map<Category>(categoryDto);

            await _categoryService.UpdateCategoryAsync(categoryDomain, id);

            await _categoryService.SaveAsync();
        }

        [HttpDelete("{id}")]
        public async Task Delete(Guid id)
        {
            await _categoryService.DeleteCategoryAsync(id);

            await _categoryService.SaveAsync();
        }
    }
}
