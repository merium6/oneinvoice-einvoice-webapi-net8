using Application.Features.RolePermission.Commands.Create;
using Application.Features.RolePermission.Commands.Delete;
using Application.Features.RolePermission.Commands.Update;
using Application.Features.RolePermission.Queries.Get;
using Domain.Shared;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace WebApi.Controllers;

[Authorize]
[Route("api/[controller]")]
[ApiController]
public class RolePermissionController : BaseController
{
    private readonly IMediator _mediator;

    public RolePermissionController(IMediator mediator) => _mediator = mediator;

    /// <summary>
    /// Get all Role Permissions with filtering, sorting, and pagination.
    /// </summary>
    [HttpGet]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAll([FromQuery] PaginationFilter filter) =>
        HandleResult(await _mediator.Send(new GetAllRolePermissionsQuery(filter)));

    /// <summary>
    /// Get Role Permission by ID
    /// </summary>
    [HttpGet("{id}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetById(int id) =>
        HandleResult(await _mediator.Send(new GetRolePermissionByIdQuery(id)));

    /// <summary>
    /// Get Role Permissions by Role ID
    /// </summary>
    [HttpGet("role/{roleId}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> GetByRoleId(Guid roleId) =>
        HandleResult(await _mediator.Send(new GetRolePermissionsByRoleIdQuery(roleId)));

    /// <summary>
    /// Get Role Permissions by Permission ID
    /// </summary>
    [HttpGet("permission/{permissionId}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> GetByPermissionId(Guid permissionId) =>
        HandleResult(await _mediator.Send(new GetRolePermissionsByPermissionIdQuery(permissionId)));

    /// <summary>
    /// Create a new Role Permission
    /// </summary>
    [HttpPost]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Create([FromBody] CreateRolePermissionCommand command) =>
        HandleResult(await _mediator.Send(command), StatusCodes.Status201Created);

    /// <summary>
    /// Update an existing Role Permission
    /// </summary>
    [HttpPut("{id}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Update(int id, [FromBody] UpdateRolePermissionRequest request)
    {
        var command = new UpdateRolePermissionCommand(id, request.RoleId, request.PermissionId);
        return HandleResult(await _mediator.Send(command));
    }

    /// <summary>
    /// Delete a Role Permission
    /// </summary>
    [HttpDelete("{id}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(int id) =>
        HandleResult(await _mediator.Send(new DeleteRolePermissionCommand(id)));
}