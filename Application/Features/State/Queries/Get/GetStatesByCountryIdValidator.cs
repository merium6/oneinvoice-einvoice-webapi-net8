using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Features.State.Queries.Get;
public sealed class GetStatesByCountryIdValidator : AbstractValidator<GetStatesByCountryIdQuery>
{
    public GetStatesByCountryIdValidator()
    {
        RuleFor(x => x.CountryId)
            .GreaterThan(0)
            .WithMessage("Invalid Country ID.");
    }
}