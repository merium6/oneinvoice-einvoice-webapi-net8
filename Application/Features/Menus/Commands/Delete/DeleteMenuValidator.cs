using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Features.Menus.Commands.Delete;

public sealed class DeleteMenuValidator : AbstractValidator<DeleteMenuCommand>
{
    public DeleteMenuValidator()
    {
        RuleFor(x => x.Id)
            .GreaterThan(0).WithMessage("Invalid Menu ID.");
    }
}
