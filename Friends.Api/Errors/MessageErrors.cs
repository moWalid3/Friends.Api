using ErrorOr;

namespace Friends.Api.Errors;

public static class MessageErrors
{
    public static Error ValidationCannotMessageYourself() =>
        Error.Validation(description: "You cannot send a message to yourself.");

    public static Error NotFoundMember(string memberId) =>
        Error.NotFound(description: $"Member '{memberId}' was not found.");
}
