using Friends.Api.DTOs.Members;
using Friends.Api.Entities;
using System.Linq.Expressions;

namespace Friends.Api.Mapping;

public static class MemberMappings
{
    public static Expression<Func<Member, ReadMemberDto>> ToReadDtoProjection(bool isLiked)
    {
        return member => new ReadMemberDto
        {
            Id = member.Id,
            Name = member.Name,
            City = member.City,
            ImageUrl = member.ImageUrl,
            DateOfBirth = member.DateOfBirth,
            IsLiked = isLiked
        };
    }
}
