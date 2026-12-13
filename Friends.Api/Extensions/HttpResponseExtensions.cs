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
        var cookieOptions = CreateRefreshTokenCookieOptions();
        cookieOptions.Expires = DateTimeOffset.UtcNow.AddDays(expirationInDays);

        response.Cookies.Append(CookieNames.RefreshToken, refreshToken, cookieOptions);
    }

    public static void DeleteRefreshTokenCookie(this HttpResponse response)
    {
        response.Cookies.Delete(CookieNames.RefreshToken, CreateRefreshTokenCookieOptions());
    }

    public static void AppendPaginationHeaders<T>(
        this HttpResponse response,
        PagedResult<T> pagedResult)
    {
        response.Headers.Append(ResponseHeaders.TotalCount, pagedResult.TotalCount.ToString());
        response.Headers.Append(ResponseHeaders.TotalPages, pagedResult.TotalPages.ToString());
    }

    private static CookieOptions CreateRefreshTokenCookieOptions()
    {
        return new CookieOptions
        {
            HttpOnly = true,
            Secure = true,
            SameSite = SameSiteMode.None,
            Path = "/"
        };
    }
}