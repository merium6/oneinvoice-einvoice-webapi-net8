using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Features.Country.Queries.Get
{
    public sealed class GetCountryByIdValidator : AbstractValidator<GetCountryByIdQuery>
    {
        public GetCountryByIdValidator()
        {
            RuleFor(x => x.id)
                .GreaterThan(0).WithMessage("Invalid country ID.");
        }
    }
}
