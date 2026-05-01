using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Features.RolePermission.Queries.Get;
public sealed class GetRolePermissionsByPermissionIdValidator : AbstractValidator<GetRolePermissionsByPermissionIdQuery>
{
    public GetRolePermissionsByPermissionIdValidator()
    {
        RuleFor(x => x.PermissionId)
            .NotEmpty().WithMessage("Permission ID cannot be empty.")
            .NotEqual(Guid.Empty).WithMessage("Invalid Permission ID.");
    }
}