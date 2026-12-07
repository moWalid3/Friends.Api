using ErrorOr;

namespace Friends.Api.Errors;

public static class PhotoErrors
{
    public static Error ValidationUploadFailed(string message) =>
        Error.Validation(description: $"Cloudinary upload failed: {message}");

    public static Error ValidationDeletionFailed(string message) =>
        Error.Validation(description: $"Cloudinary deletion failed: {message}");
}
