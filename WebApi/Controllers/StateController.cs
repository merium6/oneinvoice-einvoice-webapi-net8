using Application.Features.ClassificationCode.Commands.Create;
using Application.Features.ClassificationCode.Commands.Delete;
using Application.Features.ClassificationCode.Commands.Update;
using Application.Features.ClassificationCode.Queries.Get;
using Application.Features.State.Commands.Create;
using Application.Features.State.Commands.Delete;
using Application.Features.State.Commands.Update;
using Application.Features.State.Queries.Get;
using Domain.Shared;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace WebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class StateController : BaseController
    {
        private readonly IMediator _mediator;
        public StateController(IMediator mediator)
        {
            _mediator = mediator;
        }
        [HttpGet]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<IActionResult> GetAll([FromQuery] PaginationFilter filter) =>
            HandleResult(await _mediator.Send(new GetAllStatesQuery(filter)));
        [HttpGet("{id}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetById(int id) =>
            HandleResult(await _mediator.Send(new GetStateByIdQuery(id)));
        [HttpPost]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> Create([FromBody] CreateStateCommand command) =>
            HandleResult(await _mediator.Send(command), StatusCodes.Status201Created);
        [HttpPut("{id}")]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> Update(int id, [FromBody] UpdateStateRequest request)
        {
            var command = new UpdateStateCommand(id, request.code, request.name, request.countryId);
            return HandleResult(await _mediator.Send(command));
        }
        [HttpDelete("{id}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> Delete(int id) =>
            HandleResult(await _mediator.Send(new DeleteStateCommand(id)));

        [HttpGet("by-country/{countryId}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetByCountryId(int countryId) =>
        HandleResult(await _mediator.Send(new GetStatesByCountryIdQuery(countryId)));

    }
}
