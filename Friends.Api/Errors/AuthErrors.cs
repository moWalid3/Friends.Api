using ErrorOr;

namespace Friends.Api.Errors;

public static class AuthErrors
{
    public static Error RegistrationFailed(string description) =>
        Error.Validation(description: description);

    public static Error ConflictEmailIsTaken(string email) =>
        Error.Conflict(description: $"Email '{email}' is already taken");

    public static Error InvalidEmailOrPassword() =>
        Error.Unauthorized(description: "The email or password is incorrect.");

    public static Error FailedRefreshToken() =>
        Error.Unauthorized(description: "Refresh token is missing or has expired. Please authenticate again.");
}
