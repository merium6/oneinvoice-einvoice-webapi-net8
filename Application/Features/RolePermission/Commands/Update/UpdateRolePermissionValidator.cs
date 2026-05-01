using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Features.RolePermission.Commands.Update;
public sealed class UpdateRolePermissionValidator : AbstractValidator<UpdateRolePermissionCommand>
{
    public UpdateRolePermissionValidator()
    {
        RuleFor(x => x.Id)
            .GreaterThan(0).WithMessage("Id must be greater than zero.");

        RuleFor(x => x.RoleId)
            .NotEmpty().WithMessage("RoleId is required.");

        RuleFor(x => x.PermissionId)
            .NotEmpty().WithMessage("PermissionId is required.");
    }
}