using Application.Abstractions.ThirdParty.LhdnService;
using Application.Features.ClassificationCode.Queries.Get;
using Application.Features.Invoice.Commands.CancelDocument;
using Application.Features.Invoice.Commands.Create;
using Application.Features.Invoice.Commands.RejectDocument;
using Application.Features.Invoice.Queries.Get;
using Application.Features.Invoice.Queries.GetDocument;
using Application.Features.Invoice.Queries.GetdocumentDetails;
using Application.Features.Invoice.Queries.GetDocumentTypeById;
using Application.Features.Invoice.Queries.GetDocumentTypes;
using Application.Features.Invoice.Queries.GetDocumentTypeVersion;
using Application.Features.Invoice.Queries.GetInvoiceByInvoiceNumber;
using Application.Features.Invoice.Queries.GetInvoiceDetailsQuery;
using Application.Features.Invoice.Queries.GetInvoiceListQuery;
using Application.Features.Invoice.Queries.GetInvoiceNumber;
using Application.Features.Invoice.Queries.GetNewInvoiceNumber;
using Application.Features.Invoice.Queries.GetNotifications;
using Application.Features.Invoice.Queries.GetRecentDocuments;
using Application.Features.Invoice.Queries.SenPdfInvoice;
using Domain.DTO.EmailDto;
using Domain.Shared;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace WebApi.Controllers;
//[Authorize]
[Route("api/[controller]")]
[ApiController]
public class InvoiceController : BaseController
{
    private readonly IMediator _mediator;

    public InvoiceController(IMediator mediator) => _mediator = mediator;

    /// <summary>
    /// Create a new invoice
    /// </summary>
    [HttpPost]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Create([FromBody] CreateInvoiceCommand command) =>
        HandleResult(await _mediator.Send(command), StatusCodes.Status201Created);
    /// <summary>
    /// Validate a taxpayer's TIN
    /// </summary>
    [HttpGet("validate-tin/{tin}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> ValidateTIN(
        string tin,
        [FromQuery] string idType,
        [FromQuery] string idValue,
        [FromQuery] int supplierId) // Added SupplierId as a query parameter
    {
        // You can now use idType, idValue, and supplierId as part of the validation logic, along with the TIN.
        // Assuming a mediator query with these parameters for validation
        var result = await _mediator.Send(new ValidateTINQuery(tin, idType, idValue, supplierId)); // Pass supplierId to the query
        return HandleResult(result);
    }

    ///// <summary>
    ///// Get invoices for the logged-in user's company
    ///// </summary>
    //[HttpGet("my-invoices")]
    //[ProducesResponseType(StatusCodes.Status200OK)]
    //public async Task<IActionResult> GetInvoicesForUser() =>
    //    HandleResult(await _mediator.Send(new GetInvoicesByUserCompanyQuery()));

    ///// <summary>
    ///// Get invoice details by ID
    ///// </summary>
    //[HttpGet("{id}")]
    //[ProducesResponseType(StatusCodes.Status200OK)]
    //[ProducesResponseType(StatusCodes.Status404NotFound)]
    //public async Task<IActionResult> GetInvoiceById(int id) =>
    //    HandleResult(await _mediator.Send(new GetInvoiceByIdQuery(id)));
    [HttpGet("document-types")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetDocumentTypes(
        [FromQuery] string clientId,
        [FromQuery] string clientSecret,
        [FromQuery] int supplierId
        )
    {
        var result = await _mediator.Send(new GetDocumentTypesQuery(clientId, clientSecret, supplierId));
        return Ok(result);
    }
    [HttpGet("document-types/{documentTypeId}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetDocumentTypeById(
        [FromQuery] int documentTypeId,
        [FromQuery] int supplierId)
    {
        var result = await _mediator.Send(new GetDocumentTypeByIdQuery(documentTypeId, supplierId));
        return Ok(result);
    }
    [HttpGet("document-version/{docuemtTypeId}/{versionId}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetDocumentTypeVersion(
        [FromQuery] int documentId,
        [FromQuery] int versionId,
        [FromQuery] int supplierId
        )
    {
        var result = await _mediator.Send(new GetDocumentTypeVersionQuery(documentId, versionId, supplierId));
        return Ok(result);
    }
    [HttpGet("notifications")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetNotifications(
        [FromBody] NotificationQueryParameters notificationQueryParameters,
        [FromQuery] int supplierId)
    {
        var result = await _mediator.Send(new GetNotificationsQuery(notificationQueryParameters, supplierId));
        return Ok(result);
    }
    [HttpPost("cancel-document")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> CancelDocument(
        [FromQuery] int documentId,
        [FromQuery] string reason)
    {
        var result = await _mediator.Send(new CancelDocumentCommand(documentId, reason));
        return Ok(result);
    }
    [HttpPost("reject-document")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> RejectDocument(
        [FromQuery] int documentId,
        [FromQuery] string reason)
    {
        var result = await _mediator.Send(new RejectDocumentCommand(documentId, reason));
        return Ok(result);
    }
    [HttpPost("recent-document")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetRecentDocuments(
        [FromBody] GetRecentDocumentsRequest getRecentDocumentsRequest,
        [FromQuery] int supplierId)
    {
        var result = await _mediator.Send(new GetRecentDocumentsQuery(getRecentDocumentsRequest, supplierId));
        return Ok(result);
    }
    [HttpGet("document/{documentUuid}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetDocument(
        [FromQuery] string documentId,
        [FromQuery] string format,
        [FromQuery] int supplierId )
    {
        var result = await _mediator.Send(new GetDocumentQuery(documentId, format, supplierId));
        return Ok(result);
    }
    [HttpGet("document-details/{documentUuid}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetDocumentDetails(
        [FromQuery] string documentId,
        [FromQuery] int supplierId)
    {
        var result = await _mediator.Send(new GetDocumentDetailsQuery(documentId, supplierId));
        return Ok(result);
    }
    //[HttpPost("search-taxpayer-tin")]
    //[ProducesResponseType(StatusCodes.Status200OK)]
    //[ProducesResponseType(StatusCodes.Status404NotFound)]
    //public async Task<IActionResult> SearchTaxPayerTin(
    //    [FromQuery] string clientId,
    //    [FromQuery] string clientSecret, [FromBody] string accessToken)
    //{
    //    var result = await _mediator.Send(new searcht(clientId, accessToken));
    //    return Ok(result);
    //}
    [HttpGet("invoice-number_by_id")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetInvoiceNumber(
        [FromQuery] int invoiceId)
    {
        var result = await _mediator.Send(new GetInvoiceNumberQuery(invoiceId));
        return Ok(result);
    }
    [HttpGet("invoice-number")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetInvoiceNumber()
    {
        var result = await _mediator.Send(new GetNewInvoiceNumberQuery());
        return Ok(result);
    }

    [HttpGet("list")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> GetInvoiceList([FromQuery] PaginationFilter filter, [FromQuery] string? status)
    {
        var result = await _mediator.Send(new GetInvoiceListQuery(filter, status));
        return HandleResult(result);
    }
    [HttpGet("details")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetInvoiceDetails([FromQuery] int? invoiceId, [FromQuery] string? invoiceNumber, [FromQuery] string? uuid)
    {
        var result = await _mediator.Send(new GetInvoiceDetailsQuery(invoiceId, invoiceNumber, uuid));
        return HandleResult(result);
    }
    [HttpGet("GetInvoicePdf")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetInvoicePdf([FromQuery] string? invoiceNumber, [FromQuery]int SupplierId)
    {
        var result = await _mediator.Send(new GetInvoiceDetailsBYInvoiceNumberQuery(invoiceNumber,SupplierId));
        var file = File(result.Value, "application/pdf", "Invoice.pdf");
        return file;
      // return HandleResult(Result.Success<FileContentResult>(file, "File Generate Successfully"));
    }
    [HttpPost("SendPdfInvoiceToBuyer")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> SendPdfInvoiceToBuyer([FromBody]List<SendEmailDto> sendEmailDtos)
    {
        var result = await _mediator.Send(new SendInvoicePdfToBuyerQuery(sendEmailDtos));
 
         return HandleResult(Result.Success<List<EmailStatusDto>>(result.Value,"Email  Send Successfully"));
    }

}