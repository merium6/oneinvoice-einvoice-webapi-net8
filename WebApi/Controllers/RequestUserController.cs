using Application.Features.Contactus;
using Application.Features.RequestUser.Command;
using Application.Features.UserManagement.Commands.Create;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace WebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class RequestUserController : BaseController
    {
        private readonly IMediator _mediator;

        public RequestUserController(IMediator mediator) => _mediator = mediator;


        [HttpPost("RequestDemo")]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> RequestDemo([FromBody] RequestDemoCommand command) =>
        HandleResult(await _mediator.Send(command), StatusCodes.Status201Created);
        [HttpPost("ContactUs")]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> ContactUs([FromBody] ContactUsCommand command) =>
        HandleResult(await _mediator.Send(command), StatusCodes.Status201Created);
    }
}
