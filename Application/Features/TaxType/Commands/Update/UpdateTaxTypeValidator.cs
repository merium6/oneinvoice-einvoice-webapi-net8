using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Features.TaxType.Commands.Update;

public sealed class UpdateTaxTypeValidator : AbstractValidator<UpdateTaxTypeCommand>
{
    public UpdateTaxTypeValidator()
    {
        RuleFor(x => x.Id)
            .GreaterThan(0).WithMessage("Invalid EInvoice type ID.");

        RuleFor(x => x.name)
                .NotEmpty().WithMessage("code is required")
                .MaximumLength(150).WithMessage("Code name can not exceed 150 characters");

        RuleFor(x => x.description)
            .MaximumLength(250).WithMessage("Code name can not exceed 250 characters");
    }
}
