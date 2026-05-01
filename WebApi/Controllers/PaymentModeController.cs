using Application.Features.ClassificationCode.Commands.Create;
using Application.Features.ClassificationCode.Commands.Delete;
using Application.Features.ClassificationCode.Commands.Update;
using Application.Features.ClassificationCode.Queries.Get;
using Application.Features.PaymentMode.Commands.Create;
using Application.Features.PaymentMode.Commands.Delete;
using Application.Features.PaymentMode.Commands.Update;
using Application.Features.PaymentMode.Queries.Get;
using Domain.Shared;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace WebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PaymentModeController : BaseController
    {
        private readonly IMediator _mediator;
        public PaymentModeController(IMediator mediator)
        {
            _mediator = mediator;
        }
        [HttpGet]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<IActionResult> GetAll([FromQuery] PaginationFilter filter) =>
            HandleResult(await _mediator.Send(new GetAllPaymentModeQuery(filter)));
        [HttpGet("{id}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetById(int id) =>
            HandleResult(await _mediator.Send(new GetPaymentModeByIdQuery(id)));
        [HttpPost]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> Create([FromBody] CreatePaymentModeCommand command) =>
            HandleResult(await _mediator.Send(command), StatusCodes.Status201Created);
        [HttpPut("{id}")]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> Update(int id, [FromBody] UpdatePaymentModeRequest request)
        {
            var command = new UpdatePaymentModeCommand(id, request.description, request.name);
            return HandleResult(await _mediator.Send(command));
        }
        [HttpDelete("{id}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> Delete(int id) =>
            HandleResult(await _mediator.Send(new DeletePaymentModeCommand(id)));
    }
}
