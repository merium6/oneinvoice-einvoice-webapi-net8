using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Features.ClassificationCode.Commands.Delete;

public sealed class DeleteClassificationCodeValidator : AbstractValidator<DeleteClassificationCodeCommand>
{
    public DeleteClassificationCodeValidator()
    {
        RuleFor(x => x.Id)
            .GreaterThan(0).WithMessage("Invalid classificationCode ID");
    }
}
