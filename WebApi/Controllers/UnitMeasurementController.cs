using Application.Features.ClassificationCode.Commands.Create;
using Application.Features.ClassificationCode.Commands.Delete;
using Application.Features.ClassificationCode.Commands.Update;
using Application.Features.ClassificationCode.Queries.Get;
using Application.Features.UnitMeasurement.Commands.Create;
using Application.Features.UnitMeasurement.Commands.Delete;
using Application.Features.UnitMeasurement.Commands.Update;
using Application.Features.UnitMeasurement.Queries.Get;
using Domain.Shared;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace WebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UnitMeasurementController : BaseController
    {
        private readonly IMediator _mediator;
        public UnitMeasurementController(IMediator mediator)
        {
            _mediator = mediator;
        }
        [HttpGet]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<IActionResult> GetAll([FromQuery] PaginationFilter filter) =>
            HandleResult(await _mediator.Send(new GetAllUnitMeasurementsQuery(filter)));
        [HttpGet("{id}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetById(int id) =>
            HandleResult(await _mediator.Send(new GetUnitMeasurementByIdQuery(id)));
        [HttpPost]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> Create([FromBody] CreateUnitMeasurementCommand command) =>
            HandleResult(await _mediator.Send(command), StatusCodes.Status201Created);
        [HttpPut("{id}")]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> Update(int id, [FromBody] UpdateUnitMeasurementRequest request)
        {
            var command = new UpdateUnitMeasurementCommand(id, request.name, request.code, request.description);
            return HandleResult(await _mediator.Send(command));
        }
        [HttpDelete("{id}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> Delete(int id) =>
            HandleResult(await _mediator.Send(new DeleteUnitMeasurementCommand(id)));
    }
}
