using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Features.MenuRole.Commands.Create;
public class CreateMenuRoleValidator : AbstractValidator<CreateMenuRoleCommand>
{
    public CreateMenuRoleValidator()
    {
        RuleFor(x => x.RoleId)
            .NotEmpty().WithMessage("Role ID is required.");

        RuleFor(x => x.MenuId)
            .GreaterThan(0).WithMessage("Menu ID must be a positive number.");
    }
}