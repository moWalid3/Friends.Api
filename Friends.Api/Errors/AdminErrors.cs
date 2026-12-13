using ErrorOr;

namespace Friends.Api.Errors;

public static class AdminErrors
{
    public static Error UserNotFound(string userId) =>
        Error.NotFound(description: $"A user with Id {userId} has not been found.");

    public static Error RoleNotFound(string role) =>
        Error.Validation(description: $"The role '{role}' does not exist.");

    public static Error RoleUpdateFailed(string message) =>
        Error.Validation(description: $"Unable to update user roles: {message}");
}
