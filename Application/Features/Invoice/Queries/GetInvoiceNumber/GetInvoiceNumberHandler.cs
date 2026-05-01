using Application.Abstractions.Messaging;
using Application.Abstractions.ThirdParty.LhdnService;
using Application.Abstractions.ThirdParty.LhdnService.DTO;
using Application.Features.ClassificationCode.Queries.Get;
using Application.Features.Invoice.Queries.Get;
using Domain.Interfaces;
using Domain.Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Features.Invoice.Queries.GetInvoiceNumber;

internal sealed class GetInvoiceNumberHandler : IQueryHandler<GetInvoiceNumberQuery, Domain.Entities.Invoice>
{
    
    private readonly IUnitOfWork _unitOfWork;
    public GetInvoiceNumberHandler(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<Result<Domain.Entities.Invoice>> Handle(GetInvoiceNumberQuery request, CancellationToken cancellationToken)
    {
        var invoice = await _unitOfWork.Invoices.GetByIdAsync(request.Id);
        if (invoice == null)
            return Result.Failure<Domain.Entities.Invoice>(new Error("Invoice.NotFound", "Invoice not found."));

        return Result.Success(invoice, "Invoice retrieved successfully.");
    }
}
