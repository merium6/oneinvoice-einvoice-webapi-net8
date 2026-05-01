using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Features.PaymentMode.Commands.Create;

public sealed class CreatePaymentModeValidator : AbstractValidator<CreatePaymentModeCommand>
{
    public CreatePaymentModeValidator()
    {
        RuleFor(x => x.name)
                .NotEmpty().WithMessage("Name is required")
                .MaximumLength(100).WithMessage("Name can not exceed 100 characters");


        RuleFor(x => x.description)
            .MaximumLength(250).WithMessage("Name can not exceed 250 characters");
    }
}
