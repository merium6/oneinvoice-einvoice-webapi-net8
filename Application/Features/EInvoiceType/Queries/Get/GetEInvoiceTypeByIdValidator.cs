using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Features.EInvoiceType.Queries.Get
{
    public sealed class GetEInvoiceTypeByIdValidator : AbstractValidator<GetEInvoiceTypeByIdQuery>
    {
        public GetEInvoiceTypeByIdValidator()
        {
            RuleFor(x => x.Id)
                .GreaterThan(0).WithMessage("Invalid EInvoiceType ID.");
        }
    }
}
