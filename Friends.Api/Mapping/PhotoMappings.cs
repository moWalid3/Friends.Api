using Friends.Api.DTOs.Photos;
using Friends.Api.Entities;
using System.Linq.Expressions;

namespace Friends.Api.Mapping;

public static class PhotoMappings
{
    public static Photo ToEntity(this PhotoUploadResultDto resultDto, string memberId)
    {
        return new Photo
        {
            Id = Guid.NewGuid().ToString(),
            Url = resultDto.Url,
            PublicId = resultDto.PublicId,
            IsApproved = false,
            MemberId = memberId
        };
    }

    public static ReadPhotoDto ToReadDto(this Photo photo)
    {
        return new ReadPhotoDto
        {
            Id = photo.Id,
            Url = photo.Url,
            PublicId = photo.PublicId,
            IsApproved = photo.IsApproved,
        };
    }

    public static Expression<Func<Photo, ReadPhotoDto>> ToReadDtoProjection()
    {
        return photo => new ReadPhotoDto
        {
            Id = photo.Id,
            Url = photo.Url,
            PublicId = photo.PublicId,
            IsApproved = photo.IsApproved,
        };
    }
}
