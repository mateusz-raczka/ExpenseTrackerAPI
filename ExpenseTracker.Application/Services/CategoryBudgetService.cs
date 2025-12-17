using AutoMapper;
using ExpenseTracker.Application.Helpers;
using ExpenseTracker.Core.Entities;
using ExpenseTracker.Core.Interfaces.Repositories;
using ExpenseTracker.Core.Interfaces.Services;
using ExpenseTracker.Core.Models;
using System.Linq.Expressions;

namespace ExpenseTracker.Application.Services
{
    public class CategoryBudgetService : ICategoryBudgetService
    {
        private readonly IGenericRepository<CategoryBudget> _categoryBudgetRepository;
        private readonly IGenericRepository<CurrencyType> _currencyTypeRepository;
        private readonly IGenericRepository<Category> _categoryRepository;
        private readonly IGenericRepository<PeriodType> _periodTypeRepository;
        private readonly IGenericRepository<Transaction> _transactionRepository;
        private readonly ICurrencyConversionService _currencyConversionService;
        private readonly IMapper _mapper;

        public CategoryBudgetService(
            IGenericRepository<CategoryBudget> categoryBudgetRepository,
            IGenericRepository<CurrencyType> currencyTypeRepository,
            IGenericRepository<Category> categoryRepository,
            IGenericRepository<PeriodType> periodTypeRepository,
            IGenericRepository<Transaction> transactionRepository,
            ICurrencyConversionService currencyConversionService,
            IMapper mapper
            )
        {
            _categoryBudgetRepository = categoryBudgetRepository ?? throw new ArgumentNullException(nameof(categoryBudgetRepository));
            _currencyTypeRepository = currencyTypeRepository ?? throw new ArgumentNullException(nameof(currencyTypeRepository));
            _categoryRepository = categoryRepository ?? throw new ArgumentNullException(nameof(categoryRepository));
            _periodTypeRepository = periodTypeRepository ?? throw new ArgumentNullException(nameof(periodTypeRepository));
            _transactionRepository = transactionRepository ?? throw new ArgumentNullException(nameof(transactionRepository));
            _currencyConversionService = currencyConversionService ?? throw new ArgumentNullException(nameof(currencyConversionService));
            _mapper = mapper ?? throw new ArgumentNullException(nameof(mapper));
        }

        public async Task<IEnumerable<CategoryBudgetCalculated>> GetAllCategoryBudgetsAsync(
            Expression<Func<CategoryBudget, bool>> filter = null,
            Func<IQueryable<CategoryBudget>, IOrderedQueryable<CategoryBudget>> orderBy = null,
            int? pageNumber = null,
            int? pageSize = null
            )
        {
            var categoryBudgetsPaged = await _categoryBudgetRepository.GetAllAsync(filter, orderBy, pageNumber, pageSize);
            var categoryBudgets = categoryBudgetsPaged.Results;

            var results = new List<CategoryBudgetCalculated>();

            foreach (var budget in categoryBudgets)
            {
                var calculated = _mapper.Map<CategoryBudgetCalculated>(budget);
                calculated.Amount = await GetTransactionsValueForPeriodAndCategoryAsync(budget.PeriodType, budget.CategoryId, budget.CurrencyType.Name);
                results.Add(calculated);
            }

            return results;
        }

        public async Task<CategoryBudgetCalculated?> GetCategoryBudgetByIdAsync(Guid id)
        {
            var categoryBudget = await _categoryBudgetRepository.GetByIdAsync(id);
            if (categoryBudget == null)
                return null;

            var calculated = _mapper.Map<CategoryBudgetCalculated>(categoryBudget);
            calculated.Amount = await GetTransactionsValueForPeriodAndCategoryAsync(categoryBudget.PeriodType, categoryBudget.CategoryId, categoryBudget.CurrencyType.Name);

            return calculated;
        }

        public async Task<CategoryBudgetCalculated> AddCategoryBudgetAsync(CategoryBudget categoryBudget)
        {
            if (categoryBudget == null)
                throw new ApplicationException("Failed to create - category budget is null");

            var currencyType = await _currencyTypeRepository.GetByIdAsync(categoryBudget.CurrencyTypeId)
                ?? throw new ApplicationException("Failed to create - currency type was not found");

            var category = await _categoryRepository.GetByIdAsync(categoryBudget.CategoryId)
                ?? throw new ApplicationException("Failed to create - category was not found");

            var periodType = await _periodTypeRepository.GetByIdAsync(categoryBudget.PeriodTypeId)
                ?? throw new ApplicationException("Failed to create - period type was not found");

            Expression<Func<CategoryBudget, bool>> filter = cb =>
                cb.CategoryId == category.Id && cb.PeriodTypeId == periodType.Id;
            var exists = (await _categoryBudgetRepository.GetAllAsync(filter, null)).Results.Any();

            if (exists)
                throw new ApplicationException($"Failed to create - budget for category {category.Name} and period {periodType.Name} already exists");

            var created = await _categoryBudgetRepository.CreateAsync(categoryBudget);

            created.CurrencyType = currencyType;
            created.Category = category;
            created.PeriodType = periodType;

            var calculated = _mapper.Map<CategoryBudgetCalculated>(created);
            calculated.Amount = await GetTransactionsValueForPeriodAndCategoryAsync(created.PeriodType, created.CategoryId, created.CurrencyType.Name);

            return calculated;
        }

        public async Task<CategoryBudgetCalculated> UpdateCategoryBudgetAsync(CategoryBudget categoryBudget, Guid id)
        {
            if (categoryBudget == null)
                throw new ApplicationException("Failed to update - category budget is null");

            var currencyType = await _currencyTypeRepository.GetByIdAsync(categoryBudget.CurrencyTypeId)
                ?? throw new ApplicationException("Failed to update - currency type was not found");

            var category = await _categoryRepository.GetByIdAsync(categoryBudget.CategoryId)
                ?? throw new ApplicationException("Failed to update - category was not found");

            var periodType = await _periodTypeRepository.GetByIdAsync(categoryBudget.PeriodTypeId)
                ?? throw new ApplicationException("Failed to update - period type was not found");

            var existingBudget = await _categoryBudgetRepository.GetByIdAsync(id)
                ?? throw new ApplicationException("Failed to update - category budget not found");

            existingBudget.MaxAmount = categoryBudget.MaxAmount;
            existingBudget.CategoryId = category.Id;
            existingBudget.CurrencyTypeId = currencyType.Id;
            existingBudget.PeriodTypeId = periodType.Id;

            _categoryBudgetRepository.Update(existingBudget);

            var calculated = _mapper.Map<CategoryBudgetCalculated>(categoryBudget);
            calculated.Amount = await GetTransactionsValueForPeriodAndCategoryAsync(periodType, category.Id, existingBudget.CurrencyType.Name);

            return calculated;
        }

        public async Task DeleteCategoryBudgetAsync(Guid id)
        {
            var categoryBudget = await _categoryBudgetRepository.GetByIdAsync(id);
            if (categoryBudget == null)
                throw new ApplicationException($"Failed to delete - category budget with Id {id} was not found");

            _categoryBudgetRepository.Delete(categoryBudget);
        }

        public async Task SaveAsync()
        {
            await _categoryBudgetRepository.SaveAsync();
        }

        private async Task<decimal> GetTransactionsValueForPeriodAndCategoryAsync(PeriodType periodType, Guid categoryId, string categoryBudgetCurrency)
        {
            var (startDate, endDate) = GetCurrentPeriodRange(periodType);

            Expression<Func<Transaction, bool>> filter = t =>
                t.CreatedDate >= startDate &&
                t.CreatedDate <= endDate &&
                t.CategoryId == categoryId &&
                t.IsExpense;

            var transactions = await _transactionRepository.GetAllAsync(filter, null);


            decimal sum = 0;
            
            foreach ( var transaction in transactions.Results )
            {
                var transactionCurrency = transaction.CurrencyType.Name;
                var transactionAmount = transaction.Value;
                sum += await _currencyConversionService.ConvertAsync(transactionAmount, transactionCurrency, categoryBudgetCurrency);
            }

            return sum;
        }

        private (DateTime startDate, DateTime endDate) GetCurrentPeriodRange(PeriodType periodType)
        {
            var now = DateTime.UtcNow.Date;

            return periodType.Name switch
            {
                PeriodTypes.Weekly => (
                    startDate: now.StartOfWeek(DayOfWeek.Monday),
                    endDate: now.StartOfWeek(DayOfWeek.Monday).AddDays(7).AddTicks(-1)
                ),
                PeriodTypes.Monthly => (
                    startDate: new DateTime(now.Year, now.Month, 1),
                    endDate: new DateTime(now.Year, now.Month, 1).AddMonths(1).AddTicks(-1)
                ),
                PeriodTypes.Quarterly => GetQuarterDateRange(now),
                PeriodTypes.SemiAnnually => GetSemiAnnualDateRange(now),
                PeriodTypes.Yearly => (
                    startDate: new DateTime(now.Year, 1, 1),
                    endDate: new DateTime(now.Year, 12, 31, 23, 59, 59, 999)
                ),
                _ => throw new ArgumentOutOfRangeException(nameof(periodType.Name), "Invalid period type")
            };
        }

        private (DateTime startDate, DateTime endDate) GetQuarterDateRange(DateTime date)
        {
            int currentQuarter = ((date.Month - 1) / 3) + 1;
            DateTime start = new DateTime(date.Year, (currentQuarter - 1) * 3 + 1, 1);
            DateTime end = start.AddMonths(3).AddTicks(-1);
            return (start, end);
        }

        private (DateTime startDate, DateTime endDate) GetSemiAnnualDateRange(DateTime date)
        {
            if (date.Month <= 6)
            {
                var start = new DateTime(date.Year, 1, 1);
                var end = new DateTime(date.Year, 6, 30, 23, 59, 59, 999);
                return (start, end);
            }
            else
            {
                var start = new DateTime(date.Year, 7, 1);
                var end = new DateTime(date.Year, 12, 31, 23, 59, 59, 999);
                return (start, end);
            }
        }
    }
}
