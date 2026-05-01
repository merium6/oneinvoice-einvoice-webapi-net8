using Application.Features.MSICCode.Commands.Create;
using Application.Features.MSICCode.Commands.Delete;
using Application.Features.MSICCode.Commands.Update;
using Application.Features.MSICCode.Queries.Get;
using Domain.Shared;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace WebApi.Controllers;

[Authorize]
[Route("api/[controller]")]
[ApiController]
public class MSICCodeController : BaseController
{
    private readonly IMediator _mediator;

    public MSICCodeController(IMediator mediator) => _mediator = mediator;

    /// <summary>
    /// Get all MSIC Codes with filtering, sorting, and pagination.
    /// </summary>
    [HttpGet]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAll([FromQuery] PaginationFilter filter) =>
        HandleResult(await _mediator.Send(new GetAllMSICCodesQuery(filter)));

    /// <summary>
    /// Get MSIC Code by ID
    /// </summary>
    [HttpGet("{id}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetById(int id) =>
        HandleResult(await _mediator.Send(new GetMSICCodeByIdQuery(id)));

    /// <summary>
    /// Get MSIC Codes by Category ID
    /// </summary>
    [HttpGet("category/{categoryId}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> GetByCategoryId(int categoryId) =>
        HandleResult(await _mediator.Send(new GetMSICCodesByCategoryQuery(categoryId)));

    /// <summary>
    /// Create a new MSIC Code
    /// </summary>
    [HttpPost]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Create([FromBody] CreateMSICCodeCommand command) =>
        HandleResult(await _mediator.Send(command), StatusCodes.Status201Created);

    /// <summary>
    /// Update an existing MSIC Code
    /// </summary>
    [HttpPut("{id}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Update(int id, [FromBody] UpdateMSICCodeRequest request)
    {
        var command = new UpdateMSICCodeCommand(id,request.CategoryId, request.Code, request.Description);
        return HandleResult(await _mediator.Send(command));
    }

    /// <summary>
    /// Delete an MSIC Code
    /// </summary>
    [HttpDelete("{id}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(int id) =>
        HandleResult(await _mediator.Send(new DeleteMSICCodeCommand(id)));
}