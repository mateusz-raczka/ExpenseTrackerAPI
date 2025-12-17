using ExpenseTracker.Core.Entities;
using ExpenseTracker.Core.Interfaces.Repositories;
using ExpenseTracker.Core.Interfaces.Services;
using System.Linq.Expressions;

namespace ExpenseTracker.Application.Services
{
    public class TransactionService : ITransactionService
    {
        private readonly IGenericRepository<Transaction> _transactionRepository;
        private readonly IGenericRepository<Category> _categoryRepository;
        private readonly IGenericRepository<CurrencyType> _currencyTypeRepository;
        private readonly IGenericRepository<TransactionMethod> _transactionMethodRepository;


        public TransactionService(
            IGenericRepository<Transaction> transactionRepository,
            IGenericRepository<Category> categoryRepository,
            IGenericRepository<CurrencyType> currencyTypeRepository,
            IGenericRepository<TransactionMethod> transactionMethodRepository
            )
        {
            _transactionRepository = transactionRepository ?? throw new ArgumentNullException(nameof(transactionRepository));
            _categoryRepository = categoryRepository;
            _currencyTypeRepository = currencyTypeRepository;
            _transactionMethodRepository = transactionMethodRepository;
        }

        private async Task<IEnumerable<Transaction>> _getTransactionsAsync(
            Expression<Func<Transaction, bool>> isExpenseFilter = null,
            Expression<Func<Transaction, bool>> filter = null,
            Func<IQueryable<Transaction>, IOrderedQueryable<Transaction>> orderBy = null,
            int? pageNumber = null,
            int? pageSize = null
            )
        {
            Expression<Func<Transaction, bool>> finalFilter = isExpenseFilter != null
                ? (filter != null ? t => isExpenseFilter.Compile()(t) && filter.Compile()(t) : isExpenseFilter)
                : filter;

            var pagedResult = await _transactionRepository.GetAllAsync(finalFilter, orderBy, pageNumber, pageSize);
            return pagedResult.Results;
        }

        public async Task<IEnumerable<Transaction>> GetAllExpensesAsync(
            string filter = null,
            Func<IQueryable<Transaction>, IOrderedQueryable<Transaction>> orderBy = null,
            int? pageNumber = null,
            int? pageSize = null)
        {
            var transactionFilter = BuildTransactionFilter(filter);

            return await _getTransactionsAsync(t => t.IsExpense, transactionFilter, orderBy, pageNumber, pageSize);
        }

        public async Task<IEnumerable<Transaction>> GetAllIncomesAsync(
            string filter = null,
            Func<IQueryable<Transaction>, IOrderedQueryable<Transaction>> orderBy = null,
            int? pageNumber = null,
            int? pageSize = null)
        {
            var transactionFilter = BuildTransactionFilter(filter);

            return await _getTransactionsAsync(t => !t.IsExpense, transactionFilter, orderBy, pageNumber, pageSize);
        }

        public async Task<IEnumerable<Transaction>> GetAllTransactionsAsync(
            string filter = null,
            Func<IQueryable<Transaction>, IOrderedQueryable<Transaction>> orderBy = null,
            int? pageNumber = null,
            int? pageSize = null)
        {
            var transactionFilter = BuildTransactionFilter(filter);

            return await _getTransactionsAsync(null, transactionFilter, orderBy, pageNumber, pageSize);
        }

        public async Task<Transaction?> GetTransactionByIdAsync(Guid id)
        {
            return await _transactionRepository.GetByIdAsync(id);
        }

        public async Task<Transaction> AddTransactionAsync(Transaction transaction)
        {
            if (transaction == null)
            {
                throw new ApplicationException("Failed to create - transaction is null");
            }

            if (!transaction.IsExpense && transaction.CategoryId.HasValue)
            {
                throw new ApplicationException("Income transactions cannot have a category.");
            }

            if (transaction.IsExpense && !transaction.CategoryId.HasValue)
            {
                throw new ApplicationException("Expense transactions must have a category.");
            }

            var category = transaction.CategoryId.HasValue
                ? await _categoryRepository.GetByIdAsync(transaction.CategoryId.Value)
                : null;

            if (transaction.IsExpense && category == null)
            {
                throw new ApplicationException("Failed to create - category does not exist");
            }

            var currencyType = await _currencyTypeRepository.GetByIdAsync(transaction.CurrencyTypeId);
            if (currencyType == null)
            {
                throw new ApplicationException("Failed to create - currency type does not exist");
            }

            var transactionMethod = await _transactionMethodRepository.GetByIdAsync(transaction.TransactionMethodId);
            if (transactionMethod == null)
            {
                throw new ApplicationException("Failed to create - transaction method does not exist");
            }

            var createdTransaction = await _transactionRepository.CreateAsync(transaction);

            if (transaction.IsExpense)
            {
                transaction.Category = category;
            }
            transaction.CurrencyType = currencyType;
            transaction.TransactionMethod = transactionMethod;

            return createdTransaction;
        }


        public async Task UpdateTransaction(Transaction transaction, Guid id)
        {
            if (transaction == null)
            {
                throw new ApplicationException("Failed to update transaction - didn't provide transaction object");
            }

            var transactionToUpdate = await _transactionRepository.GetByIdAsync(id);

            if (transactionToUpdate == null)
            {
                throw new ApplicationException("Failed to update transaction - transaction does not exist");
            }

            transactionToUpdate.CategoryId = transaction.CategoryId;
            transactionToUpdate.CurrencyType = transaction.CurrencyType;
            transactionToUpdate.TransactionMethod = transaction.TransactionMethod;
            transactionToUpdate.Value = transaction.Value;

            _transactionRepository.Update(transactionToUpdate);
        }

        public async Task DeleteTransactionAsync(Guid id)
        {
            var transaction = await _transactionRepository.GetByIdAsync(id);

            if (transaction == null)
            {
                throw new ApplicationException($"Failed to delete - transaction with Id {id} was not found");
            }

            _transactionRepository.Delete(transaction);
        }

        public async Task SaveAsync()
        {
            await _transactionRepository.SaveAsync();
        }

        private Expression<Func<Transaction, bool>>? BuildTransactionFilter(string? filter)
        {
            if (string.IsNullOrEmpty(filter))
                return null;

            var filters = filter.Split(',', StringSplitOptions.RemoveEmptyEntries)
                                .Select(f => f.Split(':', 2))
                                .Where(f => f.Length == 2)
                                .ToDictionary(f => f[0].Trim().ToLower(), f => f[1].Trim());

            Guid? categoryId = filters.TryGetValue("categoryid", out var catStr) && Guid.TryParse(catStr, out var cat) ? cat : null;
            Guid? currencyTypeId = filters.TryGetValue("currencytypeid", out var curStr) && Guid.TryParse(curStr, out var cur) ? cur : null;
            Guid? transactionMethodId = filters.TryGetValue("transactionmethodid", out var methStr) && Guid.TryParse(methStr, out var meth) ? meth : null;
            bool? isExpense = filters.TryGetValue("isexpense", out var expStr) && bool.TryParse(expStr, out var exp) ? exp : null;
            DateTime? startDate = filters.TryGetValue("startdate", out var startStr) && DateTime.TryParse(startStr, out var start) ? start : null;
            DateTime? endDate = filters.TryGetValue("enddate", out var endStr) && DateTime.TryParse(endStr, out var end) ? end : null;

            return t =>
                (!categoryId.HasValue || t.CategoryId == categoryId) &&
                (!currencyTypeId.HasValue || t.CurrencyTypeId == currencyTypeId) &&
                (!transactionMethodId.HasValue || t.TransactionMethodId == transactionMethodId) &&
                (!isExpense.HasValue || t.IsExpense == isExpense) &&
                (!startDate.HasValue || t.CreatedDate >= startDate) &&
                (!endDate.HasValue || t.CreatedDate <= endDate);
        }
    }
}
