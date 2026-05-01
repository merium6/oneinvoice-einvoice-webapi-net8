using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Features.State.Queries.Get;

public sealed class GetStateByIdValidator : AbstractValidator<GetStateByIdQuery>
{
    public GetStateByIdValidator()
    {
        RuleFor(x => x.Id)
                .GreaterThan(0).WithMessage("Invalid State ID.");
    }
}
