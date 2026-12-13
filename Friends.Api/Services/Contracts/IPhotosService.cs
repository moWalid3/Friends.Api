using ErrorOr;
using Friends.Api.DTOs.Photos;

namespace Friends.Api.Services.Contracts;

public interface IPhotosService
{
    Task<ErrorOr<List<ReadPhotoDto>>> GetMemberPhotos(string memberId);
    Task<ErrorOr<ReadPhotoDto>> UploadAsync(string memberId, IFormFile file);
    Task<ErrorOr<Success>> SetMainPhotoAsync(string memberId, string photoId);
    Task<ErrorOr<Deleted>> DeleteAsync(string memberId, string photoId);
    Task<ErrorOr<Deleted>> DeleteAsync(string photoId);
}
