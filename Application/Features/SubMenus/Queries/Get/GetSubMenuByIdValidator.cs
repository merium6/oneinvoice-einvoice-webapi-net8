using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Features.SubMenus.Queries.Get;
public sealed class GetSubMenuByIdValidator : AbstractValidator<GetSubMenuByIdQuery>
{
    public GetSubMenuByIdValidator()
    {
        RuleFor(x => x.Id)
            .GreaterThan(0).WithMessage("Invalid SubMenu ID.");
    }
}