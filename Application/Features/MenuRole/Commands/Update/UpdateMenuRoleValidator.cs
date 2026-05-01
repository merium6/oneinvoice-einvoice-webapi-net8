using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Features.MenuRole.Commands.Update;
public sealed class UpdateMenuRoleValidator : AbstractValidator<UpdateMenuRoleCommand>
{
    public UpdateMenuRoleValidator()
    {
        RuleFor(x => x.Id)
            .GreaterThan(0).WithMessage("Invalid Menu Role ID.");

        RuleFor(x => x.RoleId)
            .NotEmpty().WithMessage("Role ID is required.");

        RuleFor(x => x.MenuId)
            .GreaterThan(0).WithMessage("Invalid Menu ID.");
    }
}