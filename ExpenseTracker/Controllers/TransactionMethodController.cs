using AutoMapper;
using ExpenseTracker.Core.Entities;
using ExpenseTracker.Core.Interfaces.Services;
using ExpenseTracker.DTO.Response;
using Microsoft.AspNetCore.Mvc;

namespace ExpenseTracker.Controllers
{
    [Route("api/[controller]/[action]")]
    [ApiController]
    public class TransactionMethodController : ControllerBase
    {
        private readonly ITransactionMethodService _transactionMethodService;
        private readonly IMapper _mapper;

        public TransactionMethodController(
            IMapper mapper,
            ITransactionMethodService transactionMethodService
        )
        {
            _mapper = mapper;
            _transactionMethodService = transactionMethodService;
        }

        [HttpGet]
        public async Task<IEnumerable<TransactionMethodResponse>> GetAll(
            [FromQuery] string? orderBy = null,
            [FromQuery] bool? descending = null,
            [FromQuery] int? pageNumber = null,
            [FromQuery] int? pageSize = null
        )
        {
            Func<IQueryable<TransactionMethod>, IOrderedQueryable<TransactionMethod>> orderByFunc = query =>
                orderBy?.ToLower() switch
                {
                    "name" => descending == true ? query.OrderByDescending(e => e.Name) : query.OrderBy(e => e.Name),
                    _ => query.OrderBy(m => m.Name)
                };

            var methodsDomain = await _transactionMethodService.GetAllTransactionMethodsAsync(null, orderByFunc, pageNumber, pageSize);
            var response = _mapper.Map<IEnumerable<TransactionMethodResponse>>(methodsDomain);

            return response;
        }
    }
}
