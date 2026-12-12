using ErrorOr;
using Friends.Api.CustomResults;
using Friends.Api.DTOs.Members;
using Friends.Api.RequestParameters;
using Friends.Api.RequestParameters.Member;

namespace Friends.Api.Services.Contracts;

public interface IMembersService
{
    Task<ErrorOr<PagedResult<ReadMemberDto>>> GetAllAsync(
        string currentMemberId,
        string? search,
        PaginationParameters pagination,
        MemberFilteringParameters filteringParameters,
        SortingParameters<MemberSortBy> sortingParameters);

    Task<ErrorOr<ReadMemberDetailDto>> GetByIdAsync(string currentMemberId, string neededMemberId);

    Task<ErrorOr<ReadMemberDetailDto>> UpdateAsync(string currentMemberId, UpdateMemberDto updateDto);
}
