using Domain.Interfaces;
using Domain.Shared;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Features.Invoice.Queries.GetNewInvoiceNumber;
public class GetInvoiceNumberQueryHandler : IRequestHandler<GetNewInvoiceNumberQuery, Result<string>>
{
    private readonly IInvoiceRepository _invoiceRepository;

    public GetInvoiceNumberQueryHandler(IInvoiceRepository invoiceRepository)
    {
        _invoiceRepository = invoiceRepository;
    }

    public async Task<Result<string>> Handle(GetNewInvoiceNumberQuery request, CancellationToken cancellationToken)
    {
        var currentYear = DateTime.UtcNow.Year;
        var prefix = $"INV-{currentYear}-";

        try
        {
            var lastInvoice = await _invoiceRepository.GetLastInvoiceByPrefixAsync(prefix);

            int nextNumber = 1;

            if (lastInvoice is not null)
            {
                var lastNumberPart = lastInvoice.InvoiceNumber.Substring(prefix.Length);
                if (int.TryParse(lastNumberPart, out var lastNumeric))
                {
                    nextNumber = lastNumeric + 1;
                }
            }

            var newInvoiceNumber = $"{prefix}{nextNumber.ToString("D4")}";

            return Result.Success(newInvoiceNumber, "New invoice number generated successfully.");
        }
        catch (Exception ex)
        {
            return Result.Failure<string>(new Error("InvoiceNumber.GenerationFailed", $"Failed to generate invoice number. Reason: {ex.Message}"));
        }
    }
}