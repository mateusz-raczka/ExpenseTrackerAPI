using AutoMapper;
using ExpenseTracker.Core.Entities;
using ExpenseTracker.Core.Interfaces.Services;
using ExpenseTracker.DTO.Response;
using Microsoft.AspNetCore.Mvc;

namespace ExpenseTracker.Controllers
{
    [Route("api/[controller]/[action]")]
    [ApiController]
    public class CurrencyTypeController : ControllerBase
    {
        private readonly ICurrencyTypeService _currencyTypeService;
        private readonly IMapper _mapper;

        public CurrencyTypeController(
            IMapper mapper,
            ICurrencyTypeService currencyTypeService
        )
        {
            _mapper = mapper;
            _currencyTypeService = currencyTypeService;
        }

        [HttpGet]
        public async Task<IEnumerable<CurrencyTypeResponse>> GetAll(
            [FromQuery] string? orderBy = null,
            [FromQuery] bool? descending = null,
            [FromQuery] int? pageNumber = null,
            [FromQuery] int? pageSize = null
        )
        {
            Func<IQueryable<CurrencyType>, IOrderedQueryable<CurrencyType>> orderByFunc = query =>
                orderBy?.ToLower() switch
                {
                    "name" => descending == true ? query.OrderByDescending(e => e.Name) : query.OrderBy(e => e.Name),
                    _ => query.OrderBy(c => c.Name)
                };

            var currencyTypes = await _currencyTypeService.GetAllCurrencyTypesAsync(null, orderByFunc, pageNumber, pageSize);
            return _mapper.Map<IEnumerable<CurrencyTypeResponse>>(currencyTypes);
        }
    }
}
