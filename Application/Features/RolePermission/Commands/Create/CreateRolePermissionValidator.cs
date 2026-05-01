using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Features.RolePermission.Commands.Create;
public sealed class CreateRolePermissionValidator : AbstractValidator<CreateRolePermissionCommand>
{
    public CreateRolePermissionValidator()
    {
        RuleFor(x => x.RoleId)
            .NotEmpty().WithMessage("RoleId is required.");

        RuleFor(x => x.PermissionId)
            .NotEmpty().WithMessage("PermissionId is required.");
    }
}