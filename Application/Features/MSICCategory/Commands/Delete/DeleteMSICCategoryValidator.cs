using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Features.MSICCategory.Commands.Delete;
public sealed class DeleteMSICCategoryValidator : AbstractValidator<DeleteMSICCategoryCommand>
{
    public DeleteMSICCategoryValidator()
    {
        RuleFor(x => x.Id)
            .NotEmpty().WithMessage("Invalid MSIC Category ID.");
    }
}