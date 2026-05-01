using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Features.State.Commands.Delete;

public sealed class DeleteStateValidator : AbstractValidator<DeleteStateCommand>
{
    public DeleteStateValidator()
    {
        RuleFor(x => x.Id)
            .GreaterThan(0).WithMessage("Invalid state type ID");
    }
}
