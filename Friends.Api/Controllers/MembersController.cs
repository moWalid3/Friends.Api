using Friends.Api.DTOs.Members;
using Friends.Api.Extensions;
using Friends.Api.Filters;
using Friends.Api.RequestParameters;
using Friends.Api.RequestParameters.Member;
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
        [FromQuery] string? search,
        [FromQuery] PaginationParameters pagination,
        [FromQuery] MemberFilteringParameters filteringParameters,
        [FromQuery] SortingParameters<MemberSortBy> sortingParameters)
    {
        var result = await _membersService.GetAllAsync(
            User.GetMemberId(), search, pagination, filteringParameters, sortingParameters);

        if (result.IsError)
        {
            return result.FirstError.ToProblem(this);
        }

        Response.AppendPaginationHeaders(result.Value);

        return Ok(result.Value.Items);
    }

    [HttpGet("{id}")]
    [ProducesResponseType(typeof(ReadMemberDetailDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<ReadMemberDetailDto>> GetById(string id)
    {
        var result = await _membersService.GetByIdAsync(User.GetMemberId(), id);

        if (result.IsError)
        {
            return result.FirstError.ToProblem(this);
        }

        return Ok(result.Value);
    }

    [HttpPut]
    [ServiceFilter(typeof(ValidationFilter<UpdateMemberDto>))]
    [ProducesResponseType(typeof(ReadMemberDetailDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<ReadMemberDetailDto>> Update(UpdateMemberDto updateDto)
    {
        var result = await _membersService.UpdateAsync(User.GetMemberId(), updateDto);

        if (result.IsError)
        {
            return result.FirstError.ToProblem(this);
        }

        return Ok(result.Value);
    }
}
