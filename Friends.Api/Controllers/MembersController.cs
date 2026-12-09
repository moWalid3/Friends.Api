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
public class MembersController : ControllerBase
{
    private readonly IMembersService _membersService;

    public MembersController(IMembersService membersService)
    {
        _membersService = membersService;
    }

    [HttpGet]
    [ProducesResponseType(typeof(List<ReadMemberDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<List<ReadMemberDto>>> GetMembers(
        [FromQuery] PaginationParameters pagination)
    {
        var result = await _membersService.GetAllAsync(User.GetId(), pagination);

        if (result.IsError)
        {
            return result.FirstError.ToProblem(this);
        }

        Response.AppendPaginationHeaders(result.Value);

        return Ok(result.Value.Items);
    }
}
