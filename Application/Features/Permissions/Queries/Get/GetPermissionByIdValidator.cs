using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Features.Permissions.Queries.Get;
public sealed class GetPermissionByIdValidator : AbstractValidator<GetPermissionByIdQuery>
{
    public GetPermissionByIdValidator()
    {
        RuleFor(x => x.Id)
            .NotEmpty().WithMessage("Invalid Permission ID.");
    }
}