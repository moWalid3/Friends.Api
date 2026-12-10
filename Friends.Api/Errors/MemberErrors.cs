using ErrorOr;

namespace Friends.Api.Errors;

public static class MemberErrors
{
    public static Error MemberNotFound(string id) =>
        Error.NotFound(description: $"A member with Id {id} has not been found.");
}
