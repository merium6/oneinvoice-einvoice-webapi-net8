using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Features.Organizations.Queries.Get;
public sealed class GetOrganizationByIdValidator : AbstractValidator<GetOrganizationByIdQuery>
{
    public GetOrganizationByIdValidator()
    {
        RuleFor(x => x.Id)
            .GreaterThan(0).WithMessage("Invalid Organization ID.");
    }
}