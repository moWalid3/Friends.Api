using ErrorOr;
using Friends.Api.DTOs.Photos;

namespace Friends.Api.Services.Contracts;

public interface IPhotoStorageService
{
    Task<ErrorOr<PhotoUploadResultDto>> UploadPhotoAsync(IFormFile file);
    Task<ErrorOr<Deleted>> DeletePhotoAsync(string publicId);
}
