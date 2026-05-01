using Application.Features.MenuRole.Commands.Create;
using Application.Features.MenuRole.Commands.Delete;
using Application.Features.MenuRole.Commands.Update;
using Application.Features.MenuRole.Queries.Get;
using Domain.Shared;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace WebApi.Controllers;

[Authorize]
[Route("api/[controller]")]
[ApiController]
public class MenuRoleController : BaseController
{
    private readonly IMediator _mediator;

    public MenuRoleController(IMediator mediator) => _mediator = mediator;

    /// <summary>
    /// Get all menu roles with filtering, sorting, and pagination.
    /// </summary>
    [HttpGet]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAll([FromQuery] PaginationFilter filter) =>
        HandleResult(await _mediator.Send(new GetAllMenuRolesQuery(filter)));

    /// <summary>
    /// Get menu role by ID
    /// </summary>
    [HttpGet("{id}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetById(int id) =>
        HandleResult(await _mediator.Send(new GetMenuRoleByIdQuery(id)));

    /// <summary>
    /// Get menu roles by Role ID
    /// </summary>
    [HttpGet("by-role/{roleId}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> GetByRoleId(Guid roleId) =>
        HandleResult(await _mediator.Send(new GetMenuRolesByRoleIdQuery(roleId)));

    /// <summary>
    /// Create a new menu role
    /// </summary>
    [HttpPost]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Create([FromBody] CreateMenuRoleCommand command) =>
        HandleResult(await _mediator.Send(command), StatusCodes.Status201Created);

    /// <summary>
    /// Update an existing menu role
    /// </summary>
    [HttpPut("{id}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Update(int id, [FromBody] UpdateMenuRoleRequest request)
    {
        var command = new UpdateMenuRoleCommand(id,request.RoleId, request.MenuId, request.SubMenuId);
        return HandleResult(await _mediator.Send(command));
    }

    /// <summary>
    /// Delete a menu role
    /// </summary>
    [HttpDelete("{id}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(int id) =>
        HandleResult(await _mediator.Send(new DeleteMenuRoleCommand(id)));
}