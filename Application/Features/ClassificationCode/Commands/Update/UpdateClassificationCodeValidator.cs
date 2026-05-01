using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Features.ClassificationCode.Commands.Update;

public sealed class UpdateClassificationCodeValidator : AbstractValidator<UpdateClassificationCodeCommand>
{
    public UpdateClassificationCodeValidator()
    {
        RuleFor(x => x.id)
            .GreaterThan(0).WithMessage("Invalid ClassificationCode ID.");

        RuleFor(x => x.code)
                .NotEmpty().WithMessage("Code is required")
                .MaximumLength(50).WithMessage("Code name can not exceed 50 characters");


        RuleFor(x => x.description)
            .NotEmpty().WithMessage("Description is required")
            .MaximumLength(250).WithMessage("Code name can not exceed 250 characters");
    }
}
