using CloudinaryDotNet;
using CloudinaryDotNet.Actions;
using ErrorOr;
using Friends.Api.DTOs.Photos;
using Friends.Api.Errors;
using Friends.Api.Services.Contracts;

namespace Friends.Api.Services;

public class CloudinaryPhotoStorageService : IPhotoStorageService
{
    private readonly Cloudinary _cloudinary;

    public CloudinaryPhotoStorageService(Cloudinary cloudinary)
    {
        _cloudinary = cloudinary;
    }

    public async Task<ErrorOr<PhotoUploadResultDto>> UploadPhotoAsync(IFormFile file)
    {
        var uploadResult = new ImageUploadResult();

        if (file.Length > 0)
        {
            await using var stream = file.OpenReadStream();

            var uploadParams = new ImageUploadParams
            {
                File = new FileDescription(file.FileName, stream),
                Transformation = new Transformation().Height(500).Width(500).Crop("fill").Gravity("face"),
                Folder = "photos-friends"
            };

            uploadResult = await _cloudinary.UploadAsync(uploadParams);
        }

        if (uploadResult.Error is not null)
        {
            return PhotoErrors.ValidationUploadFailed(uploadResult.Error.Message);
        }

        return new PhotoUploadResultDto(
            uploadResult.SecureUrl.ToString(),
            uploadResult.PublicId);
    }

    public async Task<ErrorOr<Deleted>> DeletePhotoAsync(string publicId)
    {
        var deletionParams = new DeletionParams(publicId);

        var deletionResult = await _cloudinary.DestroyAsync(deletionParams);

        if (deletionResult.Error is not null)
        {
            return PhotoErrors.ValidationDeletionFailed(deletionResult.Error.Message);
        }

        return Result.Deleted;
    }
}
