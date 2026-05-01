using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Features.Invoice.Queries.GetInvoiceDetail;

public sealed class GetInvoiceDetailValidator : AbstractValidator<GetInvoiceDetailQuery>
{
    public GetInvoiceDetailValidator()
    {
        RuleFor(x => x.userId)
            .NotEmpty().WithMessage("userID Value is required.");
    }
}
