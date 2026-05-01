using Application.Features.MSICCategory.Commands.Create;
using Application.Features.MSICCategory.Commands.Delete;
using Application.Features.MSICCategory.Commands.Update;
using Application.Features.MSICCategory.Queries.Get;
using Domain.Shared;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace WebApi.Controllers;

//[Authorize]
[Route("api/[controller]")]
[ApiController]
public class MSICCategoryController : BaseController
{
    private readonly IMediator _mediator;

    public MSICCategoryController(IMediator mediator) => _mediator = mediator;

    /// <summary>
    /// Get all MSIC categories with filtering, sorting, and pagination.
    /// </summary>
    [HttpGet]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAll([FromQuery] PaginationFilter filter) =>
        HandleResult(await _mediator.Send(new GetAllMSICCategoriesQuery(filter)));

    /// <summary>
    /// Get MSIC category by ID
    /// </summary>
    [HttpGet("{id}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetById(int id) =>
        HandleResult(await _mediator.Send(new GetMSICCategoryByIdQuery(id)));

    /// <summary>
    /// Create a new MSIC category
    /// </summary>
    [HttpPost]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Create([FromBody] CreateMSICCategoryCommand command) =>
        HandleResult(await _mediator.Send(command), StatusCodes.Status201Created);

    /// <summary>
    /// Update an existing MSIC category
    /// </summary>
    [HttpPut("{id}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Update(int id, [FromBody] UpdateMSICCategoryRequest request)
    {
        var command = new UpdateMSICCategoryCommand(id, request.Code, request.Description);
        return HandleResult(await _mediator.Send(command));
    }

    /// <summary>
    /// Delete an MSIC category
    /// </summary>
    [HttpDelete("{id}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(int id) =>
        HandleResult(await _mediator.Send(new DeleteMSICCategoryCommand(id)));
}