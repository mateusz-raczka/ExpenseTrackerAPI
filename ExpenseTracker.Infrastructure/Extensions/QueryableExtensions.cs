using ExpenseTracker.Core.Interfaces.Entities;
using ExpenseTracker.Core.Interfaces.Services;
using ExpenseTracker.Core.Models;
using Microsoft.EntityFrameworkCore;

namespace ExpenseTracker.Infrastructure.Extensions;

public static class QueryableExtensions
{
    public static async Task<PagedResult<T>> GetPageAsync<T>(
        this IQueryable<T> query,
        int page,
        int pageSize
        ) where T : class
    {
        var result = InitializeResult(query, page, pageSize);

        var skip = (page - 1) * pageSize;
        result.Results = await query.Skip(skip).Take(pageSize).ToListAsync();

        return result;
    }

    public static PagedResult<T> GetPage<T>(this IQueryable<T> query, int page, int pageSize) where T : class
    {
        var result = InitializeResult(query, page, pageSize);

        var skip = (page - 1) * pageSize;
        result.Results = query.Skip(skip).Take(pageSize).ToList();

        return result;
    }

    private static PagedResult<T> InitializeResult<T>(IQueryable<T> query, int page, int pageSize) where T : class
    {
        if (page <= 0 || pageSize <= 0)
            throw new ApplicationException("Neither pageNumber or pageSize can be negative or zero");

        var result = new PagedResult<T>();
        result.CurrentPage = page;
        result.PageSize = pageSize;
        result.RowCount = query.Count();

        var pageCount = (double)result.RowCount / pageSize;
        result.PageCount = (int)Math.Ceiling(pageCount);

        return result;
    }

    public static IQueryable<TEntity> ApplyAccessControl<TEntity>(
        this IQueryable<TEntity> query,
        ISessionStorageService sessionStorageService
    ) where TEntity : class
    {
        var userId = sessionStorageService?.UserData.Id;

        if (typeof(IAuditable).IsAssignableFrom(typeof(TEntity)))
        {
            return query.Where(e =>
                ((IAuditable)e).CreatedBy == userId
            );
        }

        return query;
    }
}