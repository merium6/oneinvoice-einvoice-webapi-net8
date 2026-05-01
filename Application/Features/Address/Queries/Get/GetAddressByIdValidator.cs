using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Features.Address.Queries.Get;

public sealed class GetAddressByIdValidator : AbstractValidator<GetAddressByIdQuery>
{
    public GetAddressByIdValidator()
    {
        RuleFor(x => x.Id)
                .GreaterThan(0).WithMessage("Invalid Address ID.");
    }
}
