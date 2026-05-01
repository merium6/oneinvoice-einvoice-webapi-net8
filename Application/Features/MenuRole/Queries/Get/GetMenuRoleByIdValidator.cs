using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Features.MenuRole.Queries.Get;
public sealed class GetMenuRoleByIdValidator : AbstractValidator<GetMenuRoleByIdQuery>
{
    public GetMenuRoleByIdValidator()
    {
        RuleFor(x => x.Id)
            .GreaterThan(0).WithMessage("Invalid Menu Role ID.");
    }
}
