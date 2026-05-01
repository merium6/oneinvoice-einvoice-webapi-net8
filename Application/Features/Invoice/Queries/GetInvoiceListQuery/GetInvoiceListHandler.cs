using Application.Abstractions.Messaging;
using Application.Common.Extensions;
using Domain.Enums;
using Domain.Interfaces;
using Domain.Shared;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;

namespace Application.Features.Invoice.Queries.GetInvoiceListQuery;
internal sealed class GetInvoiceListHandler : IQueryHandler<GetInvoiceListQuery, PagedResult<Domain.Entities.Invoice>>
{
    private readonly IInvoiceRepository _invoiceRepository;
    private readonly IHttpContextAccessor _httpContextAccessor;
    private readonly IUnitOfWork _unitOfWork;

    public GetInvoiceListHandler(IInvoiceRepository invoiceRepository, IHttpContextAccessor httpContextAccessor, IUnitOfWork unitOfWork)
    {
        _invoiceRepository = invoiceRepository;
        _httpContextAccessor = httpContextAccessor;
        _unitOfWork = unitOfWork;
    }

    public async Task<Result<PagedResult<Domain.Entities.Invoice>>> Handle(GetInvoiceListQuery request, CancellationToken cancellationToken)
    {
        var filter = request.Filter;
        var status = request.Status;

        var userId = _httpContextAccessor.HttpContext?.User?.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "System";
        Guid.TryParse(userId, out Guid userGuid);
        //Guid userGuid = new Guid(BitConverter.GetBytes(Convert.ToInt32(userId)));
        var userCompanyIds = await _unitOfWork.UserCompanies.GetByUserIdAsync(userGuid);
        var companyIds = userCompanyIds.Select(uc => uc.CompanyId).ToList();

        var query = _invoiceRepository.Query();
        if (companyIds?.Any() == true)
        {
            query = query.Where(i => companyIds.Contains(i.SupplierId));
        }

        if (!string.IsNullOrWhiteSpace(status))
        {
            query = query.Where(i => i.DocumentSubmissions.Any(ds => ds.Status == status));
        }

        query = query.ApplyFiltering(filter.Search, i => i.InvoiceNumber, i => i.Buyer.Name, i => i.Supplier.SupplierName);

        var sortColumn = !string.IsNullOrWhiteSpace(filter.SortColumn) ? filter.SortColumn : "CreatedAt";
        query = query.ApplySorting(sortColumn, filter.SortOrder == SortOrder.Desc ? "desc" : "asc");

        if (filter.GetAllResults)
        {
            var allData = await query.ToListAsync(cancellationToken);
            return Result.Success(new PagedResult<Domain.Entities.Invoice>(allData, 1, allData.Count, allData.Count), "All invoices retrieved successfully.");
        }

        var pagedResult = await query.ApplyPaginationAsync(filter.PageNumber, filter.PageSize, cancellationToken);
        return Result.Success(pagedResult, "Invoices retrieved successfully.");
    }
}