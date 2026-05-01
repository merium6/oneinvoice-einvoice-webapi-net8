using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Features.PaymentMode.Commands.Update;

public sealed class UpdatePaymentModeValidator : AbstractValidator<UpdatePaymentModeCommand>
{
    public UpdatePaymentModeValidator()
    {
        RuleFor(x => x.Id)
            .GreaterThan(0).WithMessage("Invalid payment mode ID.");

        RuleFor(x => x.name)
                .NotEmpty().WithMessage("Name is required")
                .MaximumLength(100).WithMessage("Name can not exceed 100 characters");


        RuleFor(x => x.description)
            .MaximumLength(250).WithMessage("Name can not exceed 250 characters");

    }
}
