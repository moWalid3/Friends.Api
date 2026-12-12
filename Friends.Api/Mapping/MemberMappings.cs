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

    public static void UpdateFromDto(this Member member, UpdateMemberDto updateDto)
    {
        member.Name = updateDto.Name;
        member.City = updateDto.City;
        member.Country = updateDto.Country;
        member.DateOfBirth = updateDto.DateOfBirth;
        member.Description = updateDto.Description;
        member.Gender = updateDto.Gender;
    }

    public static ReadMemberDetailDto ToReadDetailDto(this Member member)
    {
        return new ReadMemberDetailDto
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

            IsLiked = false
        };
    }
}
