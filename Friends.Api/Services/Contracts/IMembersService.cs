using ErrorOr;
using Friends.Api.CustomResults;
using Friends.Api.DTOs.Members;
using Friends.Api.RequestParameters;

namespace Friends.Api.Services.Contracts;

public interface IMembersService
{
    Task<ErrorOr<PagedResult<ReadMemberDto>>> GetAllAsync(
        string currentMemberId,
        PaginationParameters pagination);
}
