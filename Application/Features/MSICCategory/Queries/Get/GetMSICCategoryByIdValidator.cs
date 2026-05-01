using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Features.MSICCategory.Queries.Get;
public sealed class GetMSICCategoryByIdValidator : AbstractValidator<GetMSICCategoryByIdQuery>
{
    public GetMSICCategoryByIdValidator()
    {
        RuleFor(x => x.Id)
            .GreaterThan(0).WithMessage("Invalid Category ID.");
    }
}