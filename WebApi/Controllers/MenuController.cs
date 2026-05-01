using Application.Features.Menus.Commands.Create;
using Application.Features.Menus.Commands.Delete;
using Application.Features.Menus.Commands.Update;
using Application.Features.Menus.Queries.Get;
using Domain.Shared;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace WebApi.Controllers;

[Authorize]
[Route("api/[controller]")]
[ApiController]
public class MenuController : BaseController
{
    private readonly IMediator _mediator;

    public MenuController(IMediator mediator) => _mediator = mediator;

    ///// <summary>
    ///// Get all menus
    ///// </summary>
    //[HttpGet]
    //[ProducesResponseType(StatusCodes.Status200OK)]
    //public async Task<IActionResult> GetAll() =>
    //    HandleResult(await _mediator.Send(new GetAllMenusQuery()));

    /// <summary>
    /// Get all menus with filtering, sorting, and pagination.
    /// </summary>
    [HttpGet]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAll([FromQuery] PaginationFilter filter) =>
        HandleResult(await _mediator.Send(new GetAllMenusQuery(filter)));
     

    /// <summary>
    /// Get menu by ID
    /// </summary>
    [HttpGet("{id}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetById(int id) =>
        HandleResult(await _mediator.Send(new GetMenuByIdQuery(id)));

    /// <summary>
    /// Create a new menu
    /// </summary>
    [HttpPost]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Create([FromBody] CreateMenuCommand command) =>
        HandleResult(await _mediator.Send(command), StatusCodes.Status201Created);

    /// <summary>
    /// Update an existing menu
    /// </summary>
    [HttpPut("{id}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Update(int id, [FromBody] UpdateMenuRequest request)
    {
        var command = new UpdateMenuCommand(id, request.Name, request.Path ,request.Icon);
        return HandleResult(await _mediator.Send(command));
    }

    /// <summary>
    /// Delete a menu
    /// </summary>
    [HttpDelete("{id}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(int id) =>
        HandleResult(await _mediator.Send(new DeleteMenuCommand(id)));

   

}
