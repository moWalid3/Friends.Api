using ErrorOr;
using Friends.Api.CustomResults;
using Friends.Api.DTOs.Members;
using Friends.Api.RequestParameters;

namespace Friends.Api.Services.Contracts;

public interface ILikesService
{
    Task<ErrorOr<Success>> ToggleAsync(string currentMemberId, string otherMemberId);

    Task<ErrorOr<PagedResult<ReadMemberDto>>> GetLikedMembersAsync(
        string currentMemberId,
        PaginationParameters pagination);

    Task<ErrorOr<PagedResult<ReadMemberDto>>> GetMembersWhoLikedMeAsync(
        string currentMemberId,
        PaginationParameters pagination);

    Task<ErrorOr<PagedResult<ReadMemberDto>>> GetMutualLikesAsync(
        string currentMemberId,
        PaginationParameters pagination);
}
