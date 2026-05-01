using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Features.Company.Queries.Get;
public sealed class GetCompanyByIdValidator : AbstractValidator<GetCompanyByIdQuery>
{
    public GetCompanyByIdValidator()
    {
        RuleFor(x => x.Id)
            .GreaterThan(0).WithMessage("Invalid Company ID.");
    }
}