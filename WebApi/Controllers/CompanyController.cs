using Application.Features.Company.Commands.Create;
using Application.Features.Company.Commands.Delete;
using Application.Features.Company.Commands.Update;
using Application.Features.Company.Queries.Get;
using Domain.Shared;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace WebApi.Controllers;

//[Authorize]
[Route("api/[controller]")]
[ApiController]
public class CompanyController : BaseController
{
    private readonly IMediator _mediator;

    public CompanyController(IMediator mediator) => _mediator = mediator;

    /// <summary>
    /// Get all companies with filtering, sorting, and pagination.
    /// </summary>
    [HttpGet]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAll([FromQuery] PaginationFilter filter) =>
        HandleResult(await _mediator.Send(new GetAllCompaniesQuery(filter)));

    /// <summary>
    /// Get company by ID
    /// </summary>
    [HttpGet("{id}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetById(int id) =>
        HandleResult(await _mediator.Send(new GetCompanyByIdQuery(id)));

    /// <summary>
    /// Get companies by Organization ID
    /// </summary>
    [HttpGet("by-organization/{organizationId}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> GetByOrganizationId(int organizationId) =>
        HandleResult(await _mediator.Send(new GetCompaniesByOrganizationQuery(organizationId)));

    /// <summary>
    /// Get companies by Role ID
    /// </summary>
    [HttpGet("by-role/{roleId}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> GetByRoleId(Guid roleId) =>
        HandleResult(await _mediator.Send(new GetCompaniesByRoleQuery(roleId)));


    /// <summary>
    /// Create a new company
    /// </summary>
    [HttpPost]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Create([FromBody] CreateCompanyCommand command) =>
        HandleResult(await _mediator.Send(command), StatusCodes.Status201Created);

    /// <summary>
    /// Update an existing company
    /// </summary>
    [HttpPut("{id}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Update(int id, [FromBody] UpdateCompanyRequest request)
    {
        var command = new UpdateCompanyCommand(
            id,
            request.OrgId,
            request.MSICCodeId,
            request.SupplierName,
            request.SupplierRegistrationNumber,
            request.SupplierTIN,
            request.SupplierTourismTaxNumber,
            request.SupplierSSTNumber,
            request.SupplierEmail,
            request.SupplierBusinessActivity,
            request.SupplierContactNumber,
            request.SecretId,
            request.ClientId,
            request.Address // Include Address
        );
        return HandleResult(await _mediator.Send(command));
    }

    /// <summary>
    /// Delete a company
    /// </summary>
    [HttpDelete("{id}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(int id) =>
        HandleResult(await _mediator.Send(new DeleteCompanyCommand(id)));

    [HttpGet("GetRegCompany")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetRegCompany() =>
       HandleResult(await _mediator.Send(new GetRegCompanyQuery()));
}