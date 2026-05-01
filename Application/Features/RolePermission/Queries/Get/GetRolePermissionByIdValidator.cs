using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Features.RolePermission.Queries.Get;
public sealed class GetRolePermissionByIdValidator : AbstractValidator<GetRolePermissionByIdQuery>
{
    public GetRolePermissionByIdValidator()
    {
        RuleFor(x => x.Id)
            .NotEmpty().WithMessage("Role Permission ID cannot be empty.")
            .GreaterThan(0).WithMessage("Invalid Role Permission ID.");
    }
}
