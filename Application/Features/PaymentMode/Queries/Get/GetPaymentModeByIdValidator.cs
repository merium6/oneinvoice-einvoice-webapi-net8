using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Features.PaymentMode.Queries.Get;

public sealed class GetPaymentModeByIdValidator : AbstractValidator<GetPaymentModeByIdQuery>
{
    public GetPaymentModeByIdValidator()
    {
        RuleFor(x => x.Id)
                .GreaterThan(0).WithMessage("Invalid Payment mode ID.");
    }
}
