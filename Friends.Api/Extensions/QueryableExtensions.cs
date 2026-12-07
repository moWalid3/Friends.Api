using Friends.Api.CustomResults;
using Friends.Api.RequestParameters;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace Friends.Api.Extensions;

public static class QueryableExtensions
{
    public static async Task<PagedResult<TReadDto>> ToPagedResultAsync<TEntity, TReadDto>(
        this IQueryable<TEntity> query,
        PaginationParameters pagination,
        Expression<Func<TEntity, TReadDto>> selector)
    {
        var totalCount = await query.CountAsync();

        var items = await query
            .Select(selector)
            .Skip((pagination.PageNumber - 1) * pagination.PageSize)
            .Take(pagination.PageSize)
            .ToListAsync();

        return new PagedResult<TReadDto>(items, totalCount, pagination);
    }
}
