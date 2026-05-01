using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Features.PaymentMode.Commands.Delete;

public sealed class DeletePaymentModeValidator : AbstractValidator<DeletePaymentModeCommand>
{
    public DeletePaymentModeValidator()
    {
        RuleFor(x => x.Id)
            .GreaterThan(0).WithMessage("Invalid Payment mode type ID");
    }
}
