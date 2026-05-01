using Application.Features.ClassificationCode.Commands.Create;
using Application.Features.ClassificationCode.Commands.Delete;
using Application.Features.ClassificationCode.Commands.Update;
using Application.Features.ClassificationCode.Queries.Get;
using Application.Features.TaxType.Commands.Create;
using Application.Features.TaxType.Commands.Delete;
using Application.Features.TaxType.Commands.Update;
using Application.Features.TaxType.Queries.Get;
using Domain.Shared;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace WebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TaxTypeController : BaseController
    {
        private readonly IMediator _mediator;
        public TaxTypeController(IMediator mediator)
        {
            _mediator = mediator;
        }
        [HttpGet]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<IActionResult> GetAll([FromQuery] PaginationFilter filter) =>
            HandleResult(await _mediator.Send(new GetAllTaxTypeQuery(filter)));
        [HttpGet("{id}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetById(int id) =>
            HandleResult(await _mediator.Send(new GetTaxTypeByIdQuery(id)));
        [HttpPost]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> Create([FromBody] CreateTaxTypeCommand command) =>
            HandleResult(await _mediator.Send(command), StatusCodes.Status201Created);
        [HttpPut("{id}")]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> Update(int id, [FromBody] UpdateTaxTypeRequest request)
        {
            var command = new UpdateTaxTypeCommand(id, request.name, request.description, request.rate);
            return HandleResult(await _mediator.Send(command));
        }
        [HttpDelete("{id}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> Delete(int id) =>
            HandleResult(await _mediator.Send(new DeleteTaxTypeCommand(id)));
    }
}
