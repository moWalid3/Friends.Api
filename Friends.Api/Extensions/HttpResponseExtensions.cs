using Friends.Api.Common;
using Friends.Api.CustomResults;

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

    public static void AppendPaginationHeaders<T>(
        this HttpResponse response,
        PagedResult<T> pagedResult)
    {
        response.Headers.Append(ResponseHeaders.TotalCount, pagedResult.TotalCount.ToString());
        response.Headers.Append(ResponseHeaders.TotalPages, pagedResult.TotalPages.ToString());
    }
}
