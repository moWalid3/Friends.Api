using Friends.Api.DTOs.Members;
using Friends.Api.Extensions;
using Friends.Api.RequestParameters;
using Friends.Api.Services.Contracts;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Friends.Api.Controllers;

[Authorize]
[ApiController]
[Route("[controller]")]
public class LikesController : ControllerBase
{
    private readonly ILikesService _likesService;

    public LikesController(ILikesService likesService)
    {
        _likesService = likesService;
    }

    [HttpPost("{memberId}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult> ToggleLike(string memberId)
    {
        var result = await _likesService.ToggleAsync(User.GetMemberId(), memberId);

        if (result.IsError)
        {
            return result.FirstError.ToProblem(this);
        }

        return Ok();
    }

    [HttpGet("sent")]
    [ProducesResponseType(typeof(List<ReadMemberDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<List<ReadMemberDto>>> GetSentLikes(
        [FromQuery] PaginationParameters pagination)
    {
        var result = await _likesService.GetLikedMembersAsync(User.GetMemberId(), pagination);

        if (result.IsError)
        {
            return result.FirstError.ToProblem(this);
        }

        Response.AppendPaginationHeaders(result.Value);

        return Ok(result.Value.Items);
    }

    [HttpGet("received")]
    [ProducesResponseType(typeof(List<ReadMemberDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<List<ReadMemberDto>>> GetReceivedLikes(
        [FromQuery] PaginationParameters pagination)
    {
        var result = await _likesService.GetMembersWhoLikedMeAsync(User.GetMemberId(), pagination);

        if (result.IsError)
        {
            return result.FirstError.ToProblem(this);
        }

        Response.AppendPaginationHeaders(result.Value);

        return Ok(result.Value.Items);
    }

    [HttpGet("mutual")]
    [ProducesResponseType(typeof(List<ReadMemberDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<List<ReadMemberDto>>> GetMutualLikes(
        [FromQuery] PaginationParameters pagination)
    {
        var result = await _likesService.GetMutualLikesAsync(User.GetMemberId(), pagination);

        if (result.IsError)
        {
            return result.FirstError.ToProblem(this);
        }

        Response.AppendPaginationHeaders(result.Value);

        return Ok(result.Value.Items);
    }
}
