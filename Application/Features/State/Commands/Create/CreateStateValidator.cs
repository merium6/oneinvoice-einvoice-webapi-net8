using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Features.State.Commands.Create;

public sealed class CreateStateValidator : AbstractValidator<CreateStateCommand>
{
    public CreateStateValidator()
    {
        RuleFor(x => x.name)
            .NotEmpty().WithMessage("State name is required")
            .MaximumLength(100).WithMessage("Name can not exceed 100 characters");

        RuleFor(x => x.code)
                .NotEmpty().WithMessage("code is required")
                .MaximumLength(50).WithMessage("Code name can not exceed 50 characters");

        RuleFor(x => x.countryId)
            .NotEmpty().WithMessage("Country is required");
    }
}
