using Friends.Api.Common;

namespace Friends.Api.Extensions;

public static class HttpResponseExtensions
{
    public static void AppendRefreshTokenCookie(
        this HttpResponse response,
        string refreshToken,
        int expirationInDays)
    {
        var cookieOptions = new CookieOptions
        {
            HttpOnly = true,
            Secure = true,
            SameSite = SameSiteMode.None,
            Expires = DateTime.UtcNow.AddDays(expirationInDays)
        };

        response.Cookies.Append(CookieNames.RefreshToken, refreshToken, cookieOptions);
    }
}
