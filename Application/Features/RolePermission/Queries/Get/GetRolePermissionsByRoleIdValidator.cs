using Application.Features.RolePermission.Queries.Get;
using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

public sealed class GetRolePermissionsByRoleIdValidator : AbstractValidator<GetRolePermissionsByRoleIdQuery>
{
    public GetRolePermissionsByRoleIdValidator()
    {
        RuleFor(x => x.RoleId)
            .NotEmpty().WithMessage("Role ID cannot be empty.")
            .NotEqual(Guid.Empty).WithMessage("Invalid Role ID.");
    }
}