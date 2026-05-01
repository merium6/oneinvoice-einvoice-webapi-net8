using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Features.MSICCode.Queries.Get;
public sealed class GetMSICCodesByCategoryValidator : AbstractValidator<GetMSICCodesByCategoryQuery>
{
    public GetMSICCodesByCategoryValidator()
    {
        RuleFor(x => x.CategoryId)
            .GreaterThan(0).WithMessage("Invalid Category ID.");
    }
}