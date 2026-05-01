using Application.Features.SubMenus.Commands.Create;
using Application.Features.SubMenus.Commands.Delete;
using Application.Features.SubMenus.Commands.Update;
using Application.Features.SubMenus.Queries.Get;
using Domain.Shared;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace WebApi.Controllers;

[Authorize]
[Route("api/[controller]")]
[ApiController]
public class SubMenuController : BaseController
{
    private readonly IMediator _mediator;

    public SubMenuController(IMediator mediator) => _mediator = mediator;

    /// <summary>
    /// Get all submenus with filtering, sorting, and pagination.
    /// </summary>
    [HttpGet]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAll([FromQuery] PaginationFilter filter) =>
        HandleResult(await _mediator.Send(new GetAllSubMenusQuery(filter)));

    /// <summary>
    /// Get submenu by ID
    /// </summary>
    [HttpGet("{id}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetById(int id) =>
        HandleResult(await _mediator.Send(new GetSubMenuByIdQuery(id)));

    /// <summary>
    /// Create a new submenu
    /// </summary>
    [HttpPost]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Create([FromBody] CreateSubMenuCommand command) =>
        HandleResult(await _mediator.Send(command), StatusCodes.Status201Created);

    /// <summary>
    /// Update an existing submenu
    /// </summary>
    [HttpPut("{id}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Update(int id, [FromBody] UpdateSubMenuRequest request)
    {
        var command = new UpdateSubMenuCommand(id, request.MenuId, request.Name, request.Path, request.DotColor, request.DotShadow);
        return HandleResult(await _mediator.Send(command));
    }

    /// <summary>
    /// Delete a submenu
    /// </summary>
    [HttpDelete("{id}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(int id) =>
        HandleResult(await _mediator.Send(new DeleteSubMenuCommand(id)));
}
