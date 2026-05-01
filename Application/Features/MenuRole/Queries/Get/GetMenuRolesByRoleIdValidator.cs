using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Features.MenuRole.Queries.Get;
public sealed class GetMenuRolesByRoleIdValidator : AbstractValidator<GetMenuRolesByRoleIdQuery>
{
    public GetMenuRolesByRoleIdValidator()
    {
        RuleFor(x => x.RoleId)
            .NotEmpty().WithMessage("Role ID is required.");
    }
}