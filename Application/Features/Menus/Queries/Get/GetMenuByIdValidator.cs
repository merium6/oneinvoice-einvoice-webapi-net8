using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Features.Menus.Queries.Get;
public sealed class GetMenuByIdValidator : AbstractValidator<GetMenuByIdQuery>
{
    public GetMenuByIdValidator()
    {
        RuleFor(x => x.Id)
            .GreaterThan(0).WithMessage("Invalid Menu ID.");
    }
}