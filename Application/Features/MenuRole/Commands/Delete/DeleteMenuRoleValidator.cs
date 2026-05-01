using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Features.MenuRole.Commands.Delete;
public sealed class DeleteMenuRoleValidator : AbstractValidator<DeleteMenuRoleCommand>
{
    public DeleteMenuRoleValidator()
    {
        RuleFor(x => x.Id)
            .GreaterThan(0)
            .WithMessage("Menu Role ID must be greater than zero.");
    }
}