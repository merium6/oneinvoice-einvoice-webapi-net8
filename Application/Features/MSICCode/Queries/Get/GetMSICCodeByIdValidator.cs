using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Features.MSICCode.Queries.Get;
public sealed class GetMSICCodeByIdValidator : AbstractValidator<GetMSICCodeByIdQuery>
{
    public GetMSICCodeByIdValidator()
    {
        RuleFor(x => x.Id)
            .GreaterThan(0).WithMessage("Invalid MSIC Code ID.");
    }
}
