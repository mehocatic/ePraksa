using Microsoft.EntityFrameworkCore;

namespace ePraksa.Application.Common;

public sealed class PageResult<T>
{
    public int TotalItems { get; init; }
    public IReadOnlyList<T> Items { get; init; }
    public int TotalPages { get; init; }
    public int PageSize { get; init; }
    public int CurrentPage { get; init; }
    public static async Task<PageResult<T>> FromQueryableAsync(
        IQueryable<T> query,
        PageRequest paging,
        CancellationToken ct = default,
        bool includeTotal = true)
    {
        int totalItems = 0;
        if (includeTotal)
            totalItems = await query.CountAsync(ct);

        var items = await query
            .Skip(paging.SkipCount)
            .Take(paging.PageSize)
            .ToListAsync(ct);

        int totalPages = includeTotal && paging.PageSize > 0 
            ? (int)Math.Ceiling(totalItems / (double)paging.PageSize) 
            : 1;

        return new PageResult<T> 
        { 
            TotalItems = totalItems, 
            Items = items,
            PageSize = paging.PageSize,
            CurrentPage = paging.Page,
            TotalPages = totalPages
        };
    }
}