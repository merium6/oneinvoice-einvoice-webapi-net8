using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Features.MSICCode.Commands.Update;
public sealed class UpdateMSICCodeValidator : AbstractValidator<UpdateMSICCodeCommand>
{
    public UpdateMSICCodeValidator()
    {
        RuleFor(x => x.Id)
            .GreaterThan(0).WithMessage("Invalid MSIC Code ID.");

        RuleFor(x => x.CategoryId)
            .GreaterThan(0).WithMessage("Category ID is required.");

        RuleFor(x => x.Code)
            .NotEmpty().WithMessage("Code is required.")
            .MaximumLength(10).WithMessage("Code must not exceed 10 characters.");

        RuleFor(x => x.Description)
            .NotEmpty().WithMessage("Description is required.")
            .MaximumLength(255).WithMessage("Description must not exceed 255 characters.");
    }
}