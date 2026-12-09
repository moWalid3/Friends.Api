using ErrorOr;
using Friends.Api.CustomResults;
using Friends.Api.DataAccess;
using Friends.Api.DTOs.Members;
using Friends.Api.Extensions;
using Friends.Api.RequestParameters;
using Friends.Api.Services.Contracts;

namespace Friends.Api.Services;

public class MembersService : IMembersService
{
    private readonly AppDbContext _dbContext;

    public MembersService(AppDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<ErrorOr<PagedResult<ReadMemberDto>>> GetAllAsync(
        string currentMemberId, PaginationParameters pagination)
    {
        var query = _dbContext.Members
            .Where(member => member.Id != currentMemberId)
            .OrderBy(member => member.Id);

        var result = await query
            .Select(member => new ReadMemberDto
            {
                Id = member.Id,
                Name = member.Name,
                City = member.City,
                ImageUrl = member.ImageUrl,
                DateOfBirth = member.DateOfBirth,

                IsLiked = _dbContext.Likes.Any(like =>
                    like.SourceMemberId == currentMemberId &&
                    like.TargetMemberId == member.Id)
            })
            .ToPagedResultAsync(pagination, member => member);

        return result;
    }
}
