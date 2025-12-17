using ExpenseTracker.Core.Entities;
using ExpenseTracker.Core.Interfaces.Repositories;
using ExpenseTracker.Core.Interfaces.Services;
using ExpenseTracker.Core.Models;
using System.Globalization;
using System.Linq.Expressions;

namespace ExpenseTracker.Application.Services
{
    public class ChartService : IChartService
    {
        private readonly IGenericRepository<Transaction> _transactionRepository;
        private readonly ICurrencyConversionService _currencyConversionService;
        private readonly ICurrencyTypeService _currencyTypeService;

        public ChartService(
            IGenericRepository<Transaction> transactionRepository,
            ICurrencyConversionService currencyConversionService,
            ICurrencyTypeService currencyTypeService
        )
        {
            _transactionRepository = transactionRepository ?? throw new ArgumentNullException(nameof(transactionRepository));
            _currencyConversionService = currencyConversionService ?? throw new ArgumentNullException(nameof(currencyConversionService));
            _currencyTypeService = currencyTypeService ?? throw new ArgumentNullException(nameof(currencyTypeService));
        }

        public async Task<ChartData> GetChartDataAsync(PeriodTypes periodType, Guid targetCurrencyTypeId)
        {
            var (startDate, endDate) = GetDateRange(periodType);
            var transactions = await GetTransactionsAsync(startDate, endDate);
            var normalizedTransactions = await NormalizeTransactionsToCurrency(transactions, targetCurrencyTypeId);

            var chartColumns = periodType switch
            {
                PeriodTypes.Weekly => GetWeeklyData(normalizedTransactions, startDate),
                PeriodTypes.Monthly => GetMonthlyData(normalizedTransactions),
                PeriodTypes.Quarterly => GetQuarterlyData(normalizedTransactions),
                PeriodTypes.SemiAnnually => GetSemiAnnualData(normalizedTransactions),
                PeriodTypes.Yearly => GetYearlyData(normalizedTransactions),
                _ => throw new ArgumentException($"Unsupported period type: {periodType}", nameof(periodType))
            };

            return new ChartData
            {
                PeriodType = periodType,
                Data = chartColumns
            };
        }

        private async Task<List<Transaction>> NormalizeTransactionsToCurrency(List<Transaction> transactions, Guid targetCurrencyTypeId)
        {
            var targetCurrencyType = await _currencyTypeService.GetCurrencyTypeByIdAsync(targetCurrencyTypeId);
            var normalized = new List<Transaction>();

            foreach (var transaction in transactions)
            {
                var convertedValue = await ConvertIfNeeded(transaction.Value, transaction.CurrencyType.Name, targetCurrencyType.Name);
                normalized.Add(new Transaction
                {
                    CreatedDate = transaction.CreatedDate,
                    IsExpense = transaction.IsExpense,
                    Value = convertedValue
                });
            }

            return normalized;
        }

        private async Task<List<Transaction>> GetTransactionsAsync(DateTime startDate, DateTime endDate)
        {
            Expression<Func<Transaction, bool>> filter = t =>
                t.CreatedDate.Date >= startDate.Date &&
                t.CreatedDate.Date <= endDate.Date;

            var result = await _transactionRepository.GetAllAsync(filter, null);
            return result.Results.ToList();
        }
        private async Task<decimal> ConvertIfNeeded(decimal value, string transactionCurrency, string targetCurrencyTypeName)
        {
            return await _currencyConversionService.ConvertAsync(value, transactionCurrency, targetCurrencyTypeName);
        }

        private (DateTime Start, DateTime End) GetDateRange(PeriodTypes periodType)
        {
            var now = DateTime.UtcNow.Date;

            return periodType switch
            {
                PeriodTypes.Weekly => (now.AddDays(-6), now),
                PeriodTypes.Monthly => (now.AddMonths(-12), now),
                PeriodTypes.Quarterly => (now.AddMonths(-12), now),
                PeriodTypes.SemiAnnually => (now.AddMonths(-12), now),
                PeriodTypes.Yearly => (now.AddYears(-5), now),
                _ => throw new ArgumentException($"Invalid period type: {periodType}", nameof(periodType))
            };
        }

        private List<ChartColumnData> GetWeeklyData(List<Transaction> transactions, DateTime startDate)
        {
            var days = Enumerable.Range(0, 7)
                .Select(offset => startDate.AddDays(offset))
                .ToList();

            return days.Select(date => new ChartColumnData
            {
                Column = date.ToString("ddd", CultureInfo.InvariantCulture), // 3-letter day names
                TotalIncomes = SumTransactions(transactions, date, false),
                TotalExpenses = SumTransactions(transactions, date, true)
            }).ToList();
        }

        private List<ChartColumnData> GetMonthlyData(List<Transaction> transactions)
        {
            var now = DateTime.UtcNow.Date;
            var months = Enumerable.Range(0, 6)
                .Select(i => now.AddMonths(-i).ToString("MMM", CultureInfo.InvariantCulture))
                .Reverse()
                .ToList();

            return months.Select(month => new ChartColumnData
            {
                Column = month,
                TotalIncomes = transactions.Where(t => t.CreatedDate.ToString("MMM", CultureInfo.InvariantCulture) == month && !t.IsExpense).Sum(t => t.Value),
                TotalExpenses = transactions.Where(t => t.CreatedDate.ToString("MMM", CultureInfo.InvariantCulture) == month && t.IsExpense).Sum(t => t.Value)
            }).ToList();
        }

        private List<ChartColumnData> GetQuarterlyData(List<Transaction> transactions)
        {
            var quarters = new[] { "Q1", "Q2", "Q3", "Q4" };

            return quarters.Select(q => new ChartColumnData
            {
                Column = q,
                TotalIncomes = transactions.Where(t => GetQuarter(t.CreatedDate) == q && !t.IsExpense).Sum(t => t.Value),
                TotalExpenses = transactions.Where(t => GetQuarter(t.CreatedDate) == q && t.IsExpense).Sum(t => t.Value)
            }).ToList();
        }

        private List<ChartColumnData> GetSemiAnnualData(List<Transaction> transactions)
        {
            var halves = new[] { "H1", "H2" };

            return halves.Select(h => new ChartColumnData
            {
                Column = h,
                TotalIncomes = transactions.Where(t => GetHalfYear(t.CreatedDate) == h && !t.IsExpense).Sum(t => t.Value),
                TotalExpenses = transactions.Where(t => GetHalfYear(t.CreatedDate) == h && t.IsExpense).Sum(t => t.Value)
            }).ToList();
        }

        private List<ChartColumnData> GetYearlyData(List<Transaction> transactions)
        {
            var now = DateTime.UtcNow.Date;
            var years = Enumerable.Range(0, 5)
                .Select(i => now.AddYears(-i).Year.ToString())
                .Reverse()
                .ToList();

            return years.Select(year => new ChartColumnData
            {
                Column = year,
                TotalIncomes = transactions.Where(t => t.CreatedDate.Year.ToString() == year && !t.IsExpense).Sum(t => t.Value),
                TotalExpenses = transactions.Where(t => t.CreatedDate.Year.ToString() == year && t.IsExpense).Sum(t => t.Value)
            }).ToList();
        }

        private decimal SumTransactions(List<Transaction> transactions, DateTime date, bool isExpense)
        {
            return transactions
                .Where(t => t.CreatedDate.Date == date.Date && t.IsExpense == isExpense)
                .Sum(t => t.Value);
        }

        private string GetQuarter(DateTime date)
        {
            return $"Q{((date.Month - 1) / 3) + 1}";
        }

        private string GetHalfYear(DateTime date)
        {
            return date.Month <= 6 ? "H1" : "H2";
        }
    }
}