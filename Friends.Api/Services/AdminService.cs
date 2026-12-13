using ErrorOr;
using Friends.Api.DataAccess;
using Friends.Api.DTOs.Admin;
using Friends.Api.DTOs.Photos;
using Friends.Api.Entities;
using Friends.Api.Errors;
using Friends.Api.Mapping;
using Friends.Api.Services.Contracts;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace Friends.Api.Services;

public class AdminService : IAdminService
{
    private readonly AppDbContext _dbContext;
    private readonly UserManager<AppUser> _userManager;
    private readonly RoleManager<IdentityRole> _roleManager;
    private readonly IPhotosService _photosService;

    public AdminService(
        AppDbContext dbContext,
        UserManager<AppUser> userManager,
        RoleManager<IdentityRole> roleManager,
        IPhotosService photosService)
    {
        _dbContext = dbContext;
        _userManager = userManager;
        _roleManager = roleManager;
        _photosService = photosService;
    }

    public async Task<ErrorOr<List<ReadUserWithRolesDto>>> GetUsersWithRolesAsync()
    {
        var users = await _userManager.Users.ToListAsync();
        var usersWithRoles = new List<ReadUserWithRolesDto>(users.Count);

        foreach (var user in users)
        {
            var roles = await _userManager.GetRolesAsync(user);
            usersWithRoles.Add(user.ToReadUserWithRolesDto(roles));
        }

        return usersWithRoles;
    }

    public async Task<ErrorOr<ReadUserWithRolesDto>> EditRolesAsync(
        string userId,
        EditRolesDto editRolesDto)
    {
        var user = await _userManager.FindByIdAsync(userId);

        if (user is null)
        {
            return AdminErrors.UserNotFound(userId);
        }

        var requestedRoles = editRolesDto.Roles
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .ToList();

        foreach (var role in requestedRoles)
        {
            if (!await _roleManager.RoleExistsAsync(role))
            {
                return AdminErrors.RoleNotFound(role);
            }
        }

        var currentRoles = await _userManager.GetRolesAsync(user);
        var rolesToAdd = requestedRoles
            .Except(currentRoles, StringComparer.OrdinalIgnoreCase)
            .ToList();
        var rolesToRemove = currentRoles
            .Except(requestedRoles, StringComparer.OrdinalIgnoreCase)
            .ToList();

        await using var transaction = await _dbContext.Database.BeginTransactionAsync();

        var addResult = await _userManager.AddToRolesAsync(user, rolesToAdd);
        if (!addResult.Succeeded)
        {
            return AdminErrors.RoleUpdateFailed(string.Join(" ", addResult.Errors.Select(error => error.Description)));
        }

        var removeResult = await _userManager.RemoveFromRolesAsync(user, rolesToRemove);
        if (!removeResult.Succeeded)
        {
            return AdminErrors.RoleUpdateFailed(string.Join(" ", removeResult.Errors.Select(error => error.Description)));
        }

        await transaction.CommitAsync();

        var updatedRoles = await _userManager.GetRolesAsync(user);
        return user.ToReadUserWithRolesDto(updatedRoles);
    }

    public async Task<ErrorOr<List<ReadPhotoDto>>> GetPendingApprovalPhotosAsync()
    {
        var photos = await _dbContext.Photos
            .Where(photo => !photo.IsApproved)
            .OrderBy(photo => photo.Id)
            .Select(PhotoMappings.ToReadDtoProjection())
            .ToListAsync();

        return photos;
    }

    public async Task<ErrorOr<Success>> ApprovePhotoAsync(string photoId)
    {
        var photo = await _dbContext.Photos.FirstOrDefaultAsync(photo => photo.Id == photoId);

        if (photo is null)
        {
            return PhotoErrors.PhotoNotFound(photoId);
        }

        photo.IsApproved = true;
        await _dbContext.SaveChangesAsync();
        return Result.Success;
    }

    public Task<ErrorOr<Deleted>> RejectPhotoAsync(string photoId)
    {
        return _photosService.DeleteAsync(photoId);
    }
}
