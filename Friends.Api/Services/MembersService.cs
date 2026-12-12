using ErrorOr;
using Friends.Api.CustomResults;
using Friends.Api.DataAccess;
using Friends.Api.DTOs.Members;
using Friends.Api.Errors;
using Friends.Api.Extensions;
using Friends.Api.Mapping;
using Friends.Api.RequestParameters;
using Friends.Api.RequestParameters.Member;
using Friends.Api.Services.Contracts;
using Microsoft.EntityFrameworkCore;

namespace Friends.Api.Services;

public class MembersService : IMembersService
{
    private readonly AppDbContext _dbContext;

    public MembersService(AppDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<ErrorOr<PagedResult<ReadMemberDto>>> GetAllAsync(
        string currentMemberId,
        string? search,
        PaginationParameters pagination,
        MemberFilteringParameters filteringParameters,
        SortingParameters<MemberSortBy> sortingParameters)
    {
        var query = _dbContext.Members
            .Where(member => member.Id != currentMemberId)
            .ApplySearching(search)
            .ApplyFiltering(filteringParameters)
            .ApplySorting(sortingParameters);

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

    public async Task<ErrorOr<ReadMemberDetailDto>> GetByIdAsync(string currentMemberId, string neededMemberId)
    {
        var member = await _dbContext.Members
            .Select(member => new ReadMemberDetailDto
            {
                Id = member.Id,
                Name = member.Name,
                City = member.City,
                Country = member.Country,
                ImageUrl = member.ImageUrl,
                DateOfBirth = member.DateOfBirth,
                Gender = member.Gender,
                Description = member.Description,
                Created = member.Created,
                LastActive = member.LastActive,

                IsLiked = _dbContext.Likes.Any(like =>
                    like.SourceMemberId == currentMemberId &&
                    like.TargetMemberId == member.Id)
            })
            .FirstOrDefaultAsync(member => member.Id == neededMemberId);

        if (member is null)
        {
            return MemberErrors.MemberNotFound(neededMemberId);
        }

        return member;
    }

    public async Task<ErrorOr<ReadMemberDetailDto>> UpdateAsync(
        string currentMemberId,
        UpdateMemberDto updateDto)
    {
        var member = await _dbContext.Members.FindAsync(currentMemberId);

        if (member is null)
        {
            return MemberErrors.MemberNotFound(currentMemberId);
        }

        member.UpdateFromDto(updateDto);

        await _dbContext.SaveChangesAsync();

        return member.ToReadDetailDto();
    }
}
