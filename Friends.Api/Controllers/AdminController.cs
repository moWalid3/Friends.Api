using Friends.Api.Common;
using Friends.Api.DTOs.Admin;
using Friends.Api.DTOs.Photos;
using Friends.Api.Extensions;
using Friends.Api.Filters;
using Friends.Api.Services.Contracts;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Friends.Api.Controllers;

[ApiController]
[Route("[controller]")]
public class AdminController : ControllerBase
{
    private readonly IAdminService _adminService;

    public AdminController(IAdminService adminService)
    {
        _adminService = adminService;
    }

    [Authorize(Roles = Roles.Admin)]
    [HttpGet("users-with-roles")]
    [ProducesResponseType(typeof(List<ReadUserWithRolesDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<ActionResult<List<ReadUserWithRolesDto>>> GetUsersWithRoles()
    {
        var result = await _adminService.GetUsersWithRolesAsync();

        if (result.IsError)
        {
            return result.FirstError.ToProblem(this);
        }

        return Ok(result.Value);
    }

    [Authorize(Roles = Roles.Admin)]
    [HttpPut("edit-roles/{userId}")]
    [ServiceFilter(typeof(ValidationFilter<EditRolesDto>))]
    [ProducesResponseType(typeof(ReadUserWithRolesDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ReadUserWithRolesDto>> EditRoles(
        string userId,
        EditRolesDto editRolesDto)
    {
        var result = await _adminService.EditRolesAsync(userId, editRolesDto);

        if (result.IsError)
        {
            return result.FirstError.ToProblem(this);
        }

        return Ok(result.Value);
    }

    [Authorize(Roles = $"{Roles.Admin},{Roles.Moderator}")]
    [HttpGet("pending-approval-photos")]
    [ProducesResponseType(typeof(List<ReadPhotoDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<ActionResult<List<ReadPhotoDto>>> GetPendingApprovalPhotos()
    {
        var result = await _adminService.GetPendingApprovalPhotosAsync();

        if (result.IsError)
        {
            return result.FirstError.ToProblem(this);
        }

        return Ok(result.Value);
    }

    [Authorize(Roles = $"{Roles.Admin},{Roles.Moderator}")]
    [HttpPut("approve-photo/{photoId}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult> ApprovePhoto(string photoId)
    {
        var result = await _adminService.ApprovePhotoAsync(photoId);

        if (result.IsError)
        {
            return result.FirstError.ToProblem(this);
        }

        return NoContent();
    }

    [Authorize(Roles = $"{Roles.Admin},{Roles.Moderator}")]
    [HttpDelete("reject-photo/{photoId}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult> RejectPhoto(string photoId)
    {
        var result = await _adminService.RejectPhotoAsync(photoId);

        if (result.IsError)
        {
            return result.FirstError.ToProblem(this);
        }

        return NoContent();
    }
}
