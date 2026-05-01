using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Features.Country.Commands.Update;

public sealed class UpdateCountryValidator : AbstractValidator<UpdateCountryCommand>
{
    public UpdateCountryValidator()
    {
        RuleFor(x => x.Id)
            .GreaterThan(0).WithMessage("Invalid country ID.");

        RuleFor(x => x.name)
                .NotEmpty().WithMessage("Country name is required")
                .MaximumLength(100).WithMessage("Country name can not exceed 100 characters");

        RuleFor(x => x.code)
            .NotEmpty().WithMessage("code is required")
            .MaximumLength(10).WithMessage("Country code can not exceed 10 characters");

        RuleFor(x => x.dialingCode)
            .NotEmpty().WithMessage("Country dialing code is required")
            .MaximumLength(10).WithMessage("Dialing code can not exceed 10 characters");
    }
}
