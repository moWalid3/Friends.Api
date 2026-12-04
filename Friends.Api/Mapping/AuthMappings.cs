using Friends.Api.DTOs.Auth;
using Friends.Api.Entities;

namespace Friends.Api.Mapping;

public static class AuthMappings
{
    public static Member ToMemberEntity(this RegisterMemberUserDto registerDto, string userId)
    {
        return new Member
        {
            Id = new Guid().ToString(),
            Name = registerDto.Name,
            City = registerDto.City,
            Country = registerDto.Country,
            Gender = registerDto.Gender,
            DateOfBirth = registerDto.DateOfBirth,
            Description = registerDto.Description,
            
            UserId = userId
        };
    }

    public static UserDto ToUserDto(this Member member, string token)
    {
        return new UserDto
        {
            Id = member.Id,
            Name = member.Name,
            ImageUrl = member.ImageUrl,
            Token = token
        };
    }
}
