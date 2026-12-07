using ErrorOr;

namespace Friends.Api.Errors;

public static class LikeErrors
{
    public static Error ValidationCanNotLikeYourself() =>
        Error.Validation(description: "You cannot like yourself.");
}
