using System.Security.Cryptography;

namespace Friends.Api.Common;

public static class RefreshToken
{
    public static string Generate()
    {
        var randomBytes = RandomNumberGenerator.GetBytes(64);
        return Convert.ToBase64String(randomBytes);
    }
}
