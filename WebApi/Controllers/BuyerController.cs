
using Application.Features.Buyers.Commands.Create;
using Application.Features.Buyers.Commands.Delete;
using Application.Features.Buyers.Commands.Update;
using Application.Features.Buyers.Queries.Get.GetAllBuyer;
using Application.Features.Buyers.Queries.Get.GetBuyerByTaxAndRegNo;
using Domain.Shared;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace WebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BuyerController : BaseController
    {
        private readonly IMediator _mediator;

        public BuyerController(IMediator mediator)
        {
            _mediator = mediator;
        }


        [HttpGet("GetAllBuyers")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<IActionResult> GetAllBuyer([FromQuery] PaginationFilter filter) {
          var result =  HandleResult(await _mediator.Send(new GetAllBuyersQuery(filter)));
            return Ok(result);
        }

       
        [HttpGet("GetBuyerByTaxAndRegNo")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetBuyerByID(
            [FromQuery] string TaxNumber,
            [FromQuery] string RegistrationNumber
            )
        {
            var result = await _mediator.Send(new GetBuyerByTaxNumberQuery(TaxNumber, RegistrationNumber));
            return Ok(result);
        }
       
        [HttpDelete("DeleteBuyerByTaxAndRegNo")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> DeleteBuyerByTaxAndRegNo([FromQuery] string TaxNumber, [FromQuery] string RegistrationNumber)
        {
            var result = await _mediator.Send(new DeleteBuyerByTaxAndRegNumberCommand(TaxNumber, RegistrationNumber));
            return Ok(result);
        }

        [HttpPut("UpdateBuyer{Id}")]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> UpdateBuyer(int Id, [FromBody] UpdateBuyerRequest request)
        {
            var command = new UpdatedBuyerCommand(Id, request.Name, request.TIN, request.IDType, request.IdentificationNumber, request.SSTRegistrationNumber, request.Email, request.AddressId, request.ContactNumber, request.Address);
            return HandleResult(await _mediator.Send(command));
        }
        [HttpPost("CreateBuyer")]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]

        public async Task<IActionResult> CreateBuyer([FromBody] CreateNewBuyerCommand command)
        {
            return HandleResult(await _mediator.Send(command), StatusCodes.Status201Created);
        }
    }
}
