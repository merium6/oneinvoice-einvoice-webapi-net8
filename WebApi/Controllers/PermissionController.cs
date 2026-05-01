using Application.Features.Permissions.Commands.Create;
using Application.Features.Permissions.Commands.Delete;
using Application.Features.Permissions.Commands.Update;
using Application.Features.Permissions.Queries.Get;
using Domain.Shared;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace WebApi.Controllers;

[Authorize]
[Route("api/[controller]")]
[ApiController]
public class PermissionController : BaseController
{
    private readonly IMediator _mediator;

    public PermissionController(IMediator mediator) => _mediator = mediator;

    /// <summary>
    /// Get all permissions with filtering, sorting, and pagination.
    /// </summary>
    [HttpGet]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAll([FromQuery] PaginationFilter filter) =>
        HandleResult(await _mediator.Send(new GetAllPermissionsQuery(filter)));

    /// <summary>
    /// Get permission by ID
    /// </summary>
    [HttpGet("{id}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetById(Guid id)
    {
        return HandleResult(await _mediator.Send(new GetPermissionByIdQuery(id)));
    }

    /// <summary>
    /// Create a new permission
    /// </summary>
    [HttpPost]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Create([FromBody] CreatePermissionCommand command) =>
        HandleResult(await _mediator.Send(command), StatusCodes.Status201Created);

    /// <summary>
    /// Update an existing permission
    /// </summary>
    [HttpPut("{id}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Update(Guid id, [FromBody] UpdatePermissionRequest request)
    {
        var command = new UpdatePermissionCommand(id, request.Name, request.ApiEndpoint, request.MenuId, request.SubMenuId);
        return HandleResult(await _mediator.Send(command));
    }

    /// <summary>
    /// Delete a permission
    /// </summary>
    [HttpDelete("{id}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(Guid id) =>
        HandleResult(await _mediator.Send(new DeletePermissionCommand(id)));
}
