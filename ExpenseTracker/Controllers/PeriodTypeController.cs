using AutoMapper;
using ExpenseTracker.Core.Entities;
using ExpenseTracker.Core.Interfaces.Services;
using ExpenseTracker.DTO.Response;
using Microsoft.AspNetCore.Mvc;

namespace ExpenseTracker.Controllers
{
    [Route("api/[controller]/[action]")]
    [ApiController]
    public class PeriodTypeController : ControllerBase
    {
        private readonly IPeriodTypeService _periodTypeService;
        private readonly IMapper _mapper;

        public PeriodTypeController(
            IMapper mapper,
            IPeriodTypeService periodTypeService
        )
        {
            _mapper = mapper;
            _periodTypeService = periodTypeService;
        }

        [HttpGet]
        public async Task<IEnumerable<PeriodTypeResponse>> GetAll(
            [FromQuery] string? orderBy = null,
            [FromQuery] bool? descending = null,
            [FromQuery] int? pageNumber = null,
            [FromQuery] int? pageSize = null
        )
        {
            Func<IQueryable<PeriodType>, IOrderedQueryable<PeriodType>> orderByFunc = query =>
                orderBy?.ToLower() switch
                {
                    "name" => descending == true ? query.OrderByDescending(e => e.Name) : query.OrderBy(e => e.Name),
                    _ => query.OrderBy(p => p.Name)
                };

            var periodTypes = await _periodTypeService.GetAllPeriodTypesAsync(null, orderByFunc, pageNumber, pageSize);
            return _mapper.Map<IEnumerable<PeriodTypeResponse>>(periodTypes);
        }
    }
}
