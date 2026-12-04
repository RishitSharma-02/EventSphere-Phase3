using EventHub.Application.Operations;
using Microsoft.EntityFrameworkCore;

namespace EventHub.Infrastructure.Operations;

internal static class Paging
{
    public static async Task<Page<T>> ReadPage<T>(this IQueryable<T> records, PageQuery query, CancellationToken ct)
    {
        var total = await records.CountAsync(ct);
        var items = await records.Skip((query.Page - 1) * query.PageSize).Take(query.PageSize).ToListAsync(ct);
        return new(items, total, query.Page, query.PageSize);
    }
}
