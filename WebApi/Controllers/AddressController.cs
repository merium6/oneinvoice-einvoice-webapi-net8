using Application.Features.Address.Commands.Create;
using Application.Features.Address.Commands.Delete;
using Application.Features.Address.Commands.Update;
using Application.Features.Address.Queries.Get;
using Application.Features.ClassificationCode.Commands.Create;
using Application.Features.ClassificationCode.Commands.Delete;
using Application.Features.ClassificationCode.Commands.Update;
using Application.Features.ClassificationCode.Queries.Get;
using Domain.Shared;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace WebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AddressController : BaseController
    {
        private readonly IMediator _mediator;
        public AddressController(IMediator mediator)
        {
            _mediator = mediator;
        }
        [HttpGet]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<IActionResult> GetAll([FromQuery] PaginationFilter filter) =>
            HandleResult(await _mediator.Send(new GetAllAddressesQuery(filter)));
        [HttpGet("{id}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetById(int id) =>
            HandleResult(await _mediator.Send(new GetAddressByIdQuery(id)));
        [HttpPost]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> Create([FromBody] CreateAddressCommand command) =>
            HandleResult(await _mediator.Send(command), StatusCodes.Status201Created);
        [HttpPut("{id}")]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> Update(int id, [FromBody] UpdateAddressRequest request)
        {
            var command = new UpdateAddressCommand(id, request.address1, request.address2, request.address3, request.postalZone, request.cityName, request.stateId, request.countryId);
            return HandleResult(await _mediator.Send(command));
        }
        [HttpDelete("{id}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> Delete(int id) =>
            HandleResult(await _mediator.Send(new DeleteAddressCommand(id)));
    }
}
