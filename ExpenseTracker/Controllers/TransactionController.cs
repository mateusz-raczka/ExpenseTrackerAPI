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
    public class TransactionController : ControllerBase
    {
        private readonly ITransactionService _transactionService;
        private readonly IMapper _mapper;

        public TransactionController(
            IMapper mapper,
            ITransactionService transactionService
        )
        {
            _mapper = mapper;
            _transactionService = transactionService;
        }

        [HttpPost]
        public async Task<TransactionResponse> Add(TransactionRequest transactionDto)
        {
            var transactionDomain = _mapper.Map<Transaction>(transactionDto);

            var createdTransactionDomain = await _transactionService.AddTransactionAsync(transactionDomain);
            await _transactionService.SaveAsync();

            var response = _mapper.Map<TransactionResponse>(createdTransactionDomain);

            return response;
        }

        [HttpGet("{id}")]
        public async Task<TransactionResponse> GetById(Guid id)
        {
            var expenseDomain = await _transactionService.GetTransactionByIdAsync(id);

            var response = _mapper.Map<TransactionResponse>(expenseDomain);

            return response;
        }

        [HttpGet]
        public async Task<IEnumerable<TransactionResponse>> GetAllTransactions(
            [FromQuery] string? orderBy = null,
            [FromQuery] bool? descending = null,
            [FromQuery] int? pageNumber = null,
            [FromQuery] int? pageSize = null,
            [FromQuery] string? filter = null
        )
        {
            Func<IQueryable<Transaction>, IOrderedQueryable<Transaction>> orderByFunc = query =>
                orderBy?.ToLower() switch
                {
                    "date" => descending == true ? query.OrderByDescending(e => e.CreatedDate) : query.OrderBy(e => e.CreatedDate),
                    "value" => descending == true ? query.OrderByDescending(e => e.Value) : query.OrderBy(e => e.Value),
                    _ => query.OrderBy(e => e.CreatedDate)
                };
            
            var transactionsDomain = await _transactionService.GetAllTransactionsAsync(filter, orderByFunc, pageNumber, pageSize);

            var response = _mapper.Map<IEnumerable<TransactionResponse>>(transactionsDomain);

            return response;
        }

        [HttpGet]
        public async Task<IEnumerable<TransactionResponse>> GetAllIncomes(
            [FromQuery] string? orderBy = null,
            [FromQuery] bool? descending = null,
            [FromQuery] int? pageNumber = null,
            [FromQuery] int? pageSize = null
        )
        {
            Func<IQueryable<Transaction>, IOrderedQueryable<Transaction>> orderByFunc = query =>
                orderBy?.ToLower() switch
                {
                    "date" => descending == true ? query.OrderByDescending(e => e.CreatedDate) : query.OrderBy(e => e.CreatedDate),
                    "value" => descending == true ? query.OrderByDescending(e => e.Value) : query.OrderBy(e => e.Value),
                    _ => query.OrderBy(e => e.CreatedDate)
                };

            var transactionsDomain = await _transactionService.GetAllIncomesAsync(null, orderByFunc, pageNumber, pageSize);

            var response = _mapper.Map<IEnumerable<TransactionResponse>>(transactionsDomain);

            return response;
        }

        [HttpGet]
        public async Task<IEnumerable<TransactionResponse>> GetAllExpenses(
            [FromQuery] string? orderBy = null,
            [FromQuery] bool? descending = null,
            [FromQuery] int? pageNumber = null,
            [FromQuery] int? pageSize = null
        )
        {
            Func<IQueryable<Transaction>, IOrderedQueryable<Transaction>> orderByFunc = query =>
                orderBy?.ToLower() switch
                {
                    "date" => descending == true ? query.OrderByDescending(e => e.CreatedDate) : query.OrderBy(e => e.CreatedDate),
                    "value" => descending == true ? query.OrderByDescending(e => e.Value) : query.OrderBy(e => e.Value),
                    _ => query.OrderBy(e => e.CreatedDate)
                };

            var transactionsDomain = await _transactionService.GetAllExpensesAsync(null, orderByFunc, pageNumber, pageSize);

            var response = _mapper.Map<IEnumerable<TransactionResponse>>(transactionsDomain);

            return response;
        }

        [HttpPut("{id:Guid}")]
        public async Task Update([FromBody] TransactionRequest transactionDto, Guid id)
        {
            var transactionDomain = _mapper.Map<Transaction>(transactionDto);

            await _transactionService.UpdateTransaction(transactionDomain, id);

            await _transactionService.SaveAsync();
        }

        [HttpDelete("{id}")]
        public async Task Delete(Guid id)
        {
            await _transactionService.DeleteTransactionAsync(id);

            await _transactionService.SaveAsync();
        }
    }
}
