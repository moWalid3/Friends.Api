using Friends.Api.DTOs.Admin;
using Friends.Api.Entities;

namespace Friends.Api.Mapping;

public static class AdminMappings
{
    public static ReadUserWithRolesDto ToReadUserWithRolesDto(
        this AppUser user,
        IEnumerable<string> roles)
    {
        return new ReadUserWithRolesDto
        {
            Id = user.Id,
            Email = user.Email!,
            Roles = roles.ToList()
        };
    }
}
