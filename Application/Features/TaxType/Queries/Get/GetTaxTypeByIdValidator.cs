using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Features.TaxType.Queries.Get;

public sealed class GetTaxTypeByIdValidator : AbstractValidator<GetTaxTypeByIdQuery>
{
    public GetTaxTypeByIdValidator()
    {
        RuleFor(x => x.Id)
                .GreaterThan(0).WithMessage("Invalid Taxtype ID.");
    }
}
