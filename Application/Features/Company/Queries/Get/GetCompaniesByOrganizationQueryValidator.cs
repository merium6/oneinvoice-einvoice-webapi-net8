using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Features.Company.Queries.Get;
public sealed class GetCompaniesByOrganizationQueryValidator : AbstractValidator<GetCompaniesByOrganizationQuery>
{
    public GetCompaniesByOrganizationQueryValidator()
    {
        RuleFor(x => x.OrganizationId)
            .GreaterThan(0).WithMessage("Invalid Organization ID.");
    }
}