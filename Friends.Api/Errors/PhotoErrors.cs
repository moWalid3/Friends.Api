using ErrorOr;

namespace Friends.Api.Errors;

public static class PhotoErrors
{
    public static Error ValidationUploadFailed(string message) =>
        Error.Validation(description: $"Cloudinary upload failed: {message}");

    public static Error ValidationDeletionFailed(string message) =>
        Error.Validation(description: $"Cloudinary deletion failed: {message}");

    public static Error ValidationMemberNotFound(string memberId) =>
        Error.Validation(description: $"A member with Id {memberId} has not been found.");

    public static Error PhotoNotFound(string id) =>
        Error.NotFound(description: $"A photo with Id {id} has not been found.");
}
