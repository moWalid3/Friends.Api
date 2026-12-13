using ErrorOr;
using Friends.Api.DataAccess;
using Friends.Api.DTOs.Photos;
using Friends.Api.Entities;
using Friends.Api.Errors;
using Friends.Api.Mapping;
using Friends.Api.Services.Contracts;
using Microsoft.EntityFrameworkCore;

namespace Friends.Api.Services;

public class PhotosService : IPhotosService
{
    private readonly AppDbContext _dbContext;
    private readonly IPhotoStorageService _photoStorageService;

    public PhotosService(AppDbContext dbContext, IPhotoStorageService photoStorageService)
    {
        _dbContext = dbContext;
        _photoStorageService = photoStorageService;
    }

    public async Task<ErrorOr<List<ReadPhotoDto>>> GetMemberPhotos(string memberId)
    {

        var member = await _dbContext.Members
            .Include(member => member.Photos)
            .FirstOrDefaultAsync(member => member.Id == memberId);

        if (member is null)
        {
            return PhotoErrors.ValidationMemberNotFound(memberId);
        }

        return member.Photos
            .Select(photo => photo.ToReadDto())
            .ToList();
    }

    public async Task<ErrorOr<ReadPhotoDto>> UploadAsync(string memberId, IFormFile file)
    {
        var result = await _photoStorageService.UploadPhotoAsync(file);

        if (result.IsError)
        {
            return result.FirstError;
        }

        var photoUploadResult = result.Value;

        var photo = photoUploadResult.ToEntity(memberId);

        _dbContext.Photos.Add(photo);
        await _dbContext.SaveChangesAsync();

        return photo.ToReadDto();
    }

    public async Task<ErrorOr<Success>> SetMainPhotoAsync(string memberId, string photoId)
    {
        var member = await _dbContext.Members.FindAsync(memberId);

        if (member is null)
        {
            return PhotoErrors.ValidationMemberNotFound(memberId);
        }

        var photo = await _dbContext.Photos.FindAsync(photoId);

        if (photo is null)
        {
            return PhotoErrors.PhotoNotFound(photoId);
        }

        member.ImageUrl = photo.Url;
        await _dbContext.SaveChangesAsync();
        return Result.Success;
    }

    public async Task<ErrorOr<Deleted>> DeleteAsync(string memberId, string photoId)
    {
        var photo = await _dbContext.Photos
            .FirstOrDefaultAsync(photo => photo.Id == photoId && photo.MemberId == memberId);

        if (photo is null)
        {
            return PhotoErrors.PhotoNotFound(photoId);
        }

        return await DeletePhotoAsync(photo);
    }

    public async Task<ErrorOr<Deleted>> DeleteAsync(string photoId)
    {
        var photo = await _dbContext.Photos.FirstOrDefaultAsync(photo => photo.Id == photoId);

        if (photo is null)
        {
            return PhotoErrors.PhotoNotFound(photoId);
        }

        return await DeletePhotoAsync(photo);
    }

    private async Task<ErrorOr<Deleted>> DeletePhotoAsync(Photo photo)
    {
        var result = await _photoStorageService.DeletePhotoAsync(photo.PublicId);

        if (result.IsError)
        {
            return result.FirstError;
        }

        _dbContext.Photos.Remove(photo);
        await _dbContext.SaveChangesAsync();
        return Result.Deleted;
    }
}
