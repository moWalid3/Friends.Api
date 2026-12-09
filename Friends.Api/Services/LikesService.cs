using ErrorOr;
using Friends.Api.CustomResults;
using Friends.Api.DataAccess;
using Friends.Api.DTOs.Members;
using Friends.Api.Entities;
using Friends.Api.Errors;
using Friends.Api.Extensions;
using Friends.Api.Mapping;
using Friends.Api.RequestParameters;
using Friends.Api.Services.Contracts;
using Microsoft.EntityFrameworkCore;

namespace Friends.Api.Services;

public class LikesService : ILikesService
{
    private readonly AppDbContext _dbContext;

    public LikesService(AppDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<ErrorOr<Success>> ToggleAsync(string currentMemberId, string otherMemberId)
    {
        if (currentMemberId == otherMemberId)
        {
            return LikeErrors.ValidationCanNotLikeYourself();
        }

        var existingLike = await _dbContext.Likes
            .FirstOrDefaultAsync(like =>
                like.SourceMemberId == currentMemberId &&
                like.TargetMemberId == otherMemberId);

        if (existingLike is null)
        {
            var like = new MemberLike
            {
                SourceMemberId = currentMemberId,
                TargetMemberId = otherMemberId
            };

            _dbContext.Likes.Add(like);
        }
        else
        {
            _dbContext.Likes.Remove(existingLike);
        }

        await _dbContext.SaveChangesAsync();
        return Result.Success;
    }

    public async Task<ErrorOr<PagedResult<ReadMemberDto>>> GetLikedMembersAsync(
        string currentMemberId,
        PaginationParameters pagination)
    {
        var query = _dbContext.Likes
            .AsNoTracking()
            .Where(like => like.SourceMemberId == currentMemberId)
            .Select(like => like.TargetMember)
            .OrderBy(member => member.Id);

        return await query.ToPagedResultAsync(
            pagination,
            MemberMappings.ToReadDtoProjection(true));
    }

    public async Task<ErrorOr<PagedResult<ReadMemberDto>>> GetMembersWhoLikedMeAsync(
        string currentMemberId,
        PaginationParameters pagination)
    {
        var query = _dbContext.Likes
            .Where(like => like.TargetMemberId == currentMemberId)
            .Select(like => like.SourceMember)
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

    public async Task<ErrorOr<PagedResult<ReadMemberDto>>> GetMutualLikesAsync(
        string currentMemberId,
        PaginationParameters pagination)
    {
        var query = _dbContext.Likes
            .Where(like =>
                like.SourceMemberId == currentMemberId &&
                _dbContext.Likes.Any(otherLike =>
                    otherLike.SourceMemberId == like.TargetMemberId &&
                    otherLike.TargetMemberId == currentMemberId))
            .Select(like => like.TargetMember)
            .OrderBy(member => member.Id);

        return await query.ToPagedResultAsync(
            pagination,
            MemberMappings.ToReadDtoProjection(true));
    }
}
