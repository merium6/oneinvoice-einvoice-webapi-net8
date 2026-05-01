using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Features.Invoice.Queries.GetInvoiceNumber;

public sealed class GetInvoiceNumberValidator : AbstractValidator<GetInvoiceNumberQuery>
{
    public GetInvoiceNumberValidator()
    {
        RuleFor(x => x.Id)
                .GreaterThan(0).WithMessage("Invalid Invoice number ID.");
    }
}
