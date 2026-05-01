using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Features.Currency.Queries.Get;

public sealed class GetCurrencyByIdValidator : AbstractValidator<GetCurrencyByIdQuery>
{
    public GetCurrencyByIdValidator()
    {
        RuleFor(x => x.Id)
                .GreaterThan(0).WithMessage("Invalid Currency ID.");
    }
}
