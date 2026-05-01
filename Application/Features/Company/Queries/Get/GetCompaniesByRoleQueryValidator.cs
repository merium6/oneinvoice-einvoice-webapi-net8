using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Features.Company.Queries.Get;
public sealed class GetCompaniesByRoleQueryValidator : AbstractValidator<GetCompaniesByRoleQuery>
{
    public GetCompaniesByRoleQueryValidator()
    {
        RuleFor(x => x.RoleId)
            .NotEmpty().WithMessage("Role ID is required.")
            .NotEqual(Guid.Empty).WithMessage("Invalid Role ID.");
    }
}