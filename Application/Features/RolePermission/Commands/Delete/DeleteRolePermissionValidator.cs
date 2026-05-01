using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Features.RolePermission.Commands.Delete;
public sealed class DeleteRolePermissionValidator : AbstractValidator<DeleteRolePermissionCommand>
{
    public DeleteRolePermissionValidator()
    {
        RuleFor(x => x.Id)
            .GreaterThan(0).WithMessage("Invalid Role Permission ID.");
    }
}