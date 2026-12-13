using ErrorOr;
using Friends.Api.DTOs.Admin;
using Friends.Api.DTOs.Photos;

namespace Friends.Api.Services.Contracts;

public interface IAdminService
{
    Task<ErrorOr<List<ReadUserWithRolesDto>>> GetUsersWithRolesAsync();
    Task<ErrorOr<ReadUserWithRolesDto>> EditRolesAsync(string userId, EditRolesDto editRolesDto);
    Task<ErrorOr<List<ReadPhotoDto>>> GetPendingApprovalPhotosAsync();
    Task<ErrorOr<Success>> ApprovePhotoAsync(string photoId);
    Task<ErrorOr<Deleted>> RejectPhotoAsync(string photoId);
}
