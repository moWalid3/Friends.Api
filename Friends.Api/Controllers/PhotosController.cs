using Friends.Api.DTOs.Photos;
using Friends.Api.Extensions;
using Friends.Api.Filters;
using Friends.Api.Services.Contracts;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Friends.Api.Controllers;

[Authorize]
[ApiController]
[Route("[controller]")]
public class PhotosController : ControllerBase
{
    private readonly IPhotosService _photosService;

    public PhotosController(IPhotosService photosService)
    {
        _photosService = photosService;
    }

    [HttpGet("{memberId}")]
    [ProducesResponseType(typeof(List<ReadPhotoDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<List<ReadPhotoDto>>> GetPhotos(string memberId)
    {
        var result = await _photosService.GetMemberPhotos(memberId);

        if (result.IsError)
        {
            return result.FirstError.ToProblem(this);
        }

        return Ok(result.Value);
    }

    [HttpPost]
    [ServiceFilter(typeof(ValidationFilter<CreatePhotoDto>))]
    [ProducesResponseType(typeof(ReadPhotoDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<ReadPhotoDto>> AddPhoto([FromForm] CreatePhotoDto createDto)
    {
        var result = await _photosService.UploadAsync(User.GetMemberId(), createDto.File!);

        if (result.IsError)
        {
            return result.FirstError.ToProblem(this);
        }

        return Ok(result.Value);
    }

    [HttpPut("{photoId}/set-main")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult> SetMainPhoto(string photoId)
    {
        var result = await _photosService.SetMainPhotoAsync(User.GetMemberId(), photoId);

        if (result.IsError)
        {
            return result.FirstError.ToProblem(this);
        }

        return NoContent();
    }

    [HttpDelete("{photoId}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult> DeletePhoto(string photoId)
    {
        var result = await _photosService.DeleteAsync(User.GetMemberId(), photoId);

        if (result.IsError)
        {
            return result.FirstError.ToProblem(this);
        }

        return Ok();
    }
}
