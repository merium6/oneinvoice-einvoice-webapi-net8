using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Features.Role.Queries.Get;
public sealed class GetRoleByIdValidator : AbstractValidator<GetRoleByIdQuery>
{
    public GetRoleByIdValidator()
    {
        RuleFor(x => x.Id)
            .NotEmpty().WithMessage("Role ID cannot be empty.")
            .NotEqual(Guid.Empty).WithMessage("Invalid Role ID.");
    }
}