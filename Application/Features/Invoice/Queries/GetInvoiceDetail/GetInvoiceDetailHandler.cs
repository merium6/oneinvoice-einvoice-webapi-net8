using Application.Abstractions.Messaging;
using Application.Abstractions.ThirdParty.LhdnService;
using Application.Abstractions.ThirdParty.LhdnService.DTO;
using Application.Features.Invoice.Queries.Get;
using Domain.Entities;
using Domain.Interfaces;
using Domain.Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Features.Invoice.Queries.GetInvoiceDetail;

public sealed class GetInvoiceDetailHandler : IQueryHandler<GetInvoiceDetailQuery, InvoiceDetailResponse>
{
    private readonly IUnitOfWork _unitOfWork;
    public GetInvoiceDetailHandler(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }
    public async Task<Result<InvoiceDetailResponse>> Handle(GetInvoiceDetailQuery request, CancellationToken cancellationToken)
    {
        Guid userGuid = new Guid(BitConverter.GetBytes(request.userId));
        var userCompanyIds = await _unitOfWork.UserCompanies.GetByUserIdAsync(userGuid);
        var companyIds = userCompanyIds.Select(uc => uc.CompanyId).ToList();

        var invoices = await _unitOfWork.Invoices.GetInvoicesByUserAsync(companyIds);
        if (invoices == null)
        {
            return Result.Failure<InvoiceDetailResponse>(new Error("Invoice.NotFound", "Invoice  not found"));
        }
        var response = new InvoiceDetailResponse
        {
            InvoiceId = invoices.Id,
            InvoiceNumber = invoices.InvoiceNumber,
            CompanyName = invoices.Supplier.SupplierName,
            InvoiceLineItems = invoices.InvoiceLineItems.Select(item => new InvoiceLineItemResponse
            {
                TaxRate = item.TaxRate,
                FeeChargeAmount = item.FeeChargeAmount,
                Subtotal = item.Subtotal,
                AmountExemptedFromTax = item.AmountExemptedFromTax,
                TaxExemptionDetails = item.TaxExemptionDetails,
                DiscountRate = item.DiscountRate,
                CountryId = item.CountryId,
                Description = item.Description,
                UnitPrice = item.UnitPrice,
                TaxAmount = item.TaxAmount,
                TotalExcludingTax = item.TotalExcludingTax,
                Quantity = item.Quantity,
                DiscountAmount = item.DiscountAmount,
                FeeChargeRate = item.FeeChargeRate,
                ProductTariffCode = item.ProductTariffCode,
                ClassificationCodeId = item.ClassificationCodeId,
                TaxTypeId = item.TaxTypeId,
                UnitMeasurementId = item.UnitMeasurementId
            }).ToList(),
            DocumentSubmissions = invoices.DocumentSubmissions.Select(doc => new DocumentInvoiceDetail
            {
                DocumentCount = doc.DocumentCount,
                SubmissionDate = doc.SubmissionDate,
                SubmissionUID = doc.SubmissionUID,
                DateTimeReceived = doc.DateTimeReceived
                
            }).ToList()
        };
        return response;
    }
}
