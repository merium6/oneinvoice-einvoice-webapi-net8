using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Features.TaxType.Commands.Create;

public sealed class CreateTaxTypeValidator : AbstractValidator<CreateTaxTypeCommand>
{
    public CreateTaxTypeValidator()
    {
        RuleFor(x => x.name)
                .NotEmpty().WithMessage("code is required")
                .MaximumLength(150).WithMessage("Code name can not exceed 150 characters");

        RuleFor(x => x.description)
            .MaximumLength(250).WithMessage("Code name can not exceed 250 characters");

    }
}
