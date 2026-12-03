using Microsoft.AspNetCore.Identity;

namespace Friends.Api.Entities;

public class AppUser : IdentityUser
{
    public string? RefreshToken { get; set; }
    public DateTime? RefreshTokenExpiry { get; set; }
}
