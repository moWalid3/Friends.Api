using Friends.Api.Entities;
using Friends.Api.RequestParameters;
using Friends.Api.RequestParameters.Member;

namespace Friends.Api.Extensions;

public static class MemberQueryableExtensions
{
    public static IQueryable<Member> ApplySearching(
       this IQueryable<Member> query,
       string? search)
    {
        search ??= search?.Trim().ToLower();

        query = query.Where(member => search == null ||
                            member.Name.ToLower().Contains(search) ||
                            member.City.ToLower().Contains(search));

        return query;
    }

    public static IQueryable<Member> ApplyFiltering(
       this IQueryable<Member> query,
       MemberFilteringParameters filteringParameters)
    {
        if (filteringParameters.Gender.HasValue)
        {
            query = query.Where(member => member.Gender == filteringParameters.Gender);
        }

        var minDob = DateOnly.FromDateTime(DateTime.Today.AddYears(-filteringParameters.MaxAge - 1));
        var maxDob = DateOnly.FromDateTime(DateTime.Today.AddYears(-filteringParameters.MinAge));

        query = query.Where(x => x.DateOfBirth >= minDob && x.DateOfBirth <= maxDob);

        return query;
    }

    public static IOrderedQueryable<Member> ApplySorting(
        this IQueryable<Member> query,
        SortingParameters<MemberSortBy> sortingParameters)
    {
        IOrderedQueryable<Member> orderedQuery = sortingParameters.SortBy switch
        {
            MemberSortBy.Created => sortingParameters.SortDirection == SortDirection.Asc ?
                query.OrderBy(member => member.Created) :
                query.OrderByDescending(member => member.Created),

            MemberSortBy.LastActive => sortingParameters.SortDirection == SortDirection.Asc ?
                query.OrderBy(member => member.LastActive) :
                query.OrderByDescending(member => member.LastActive),

            _ => query.OrderBy(member => member.Id)
        };

        orderedQuery = orderedQuery.ThenBy(member => member.Id);

        return orderedQuery;
    }
}
