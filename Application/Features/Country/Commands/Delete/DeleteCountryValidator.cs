using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Features.Country.Commands.Delete
{
    public sealed class DeleteCountryValidator : AbstractValidator<DeleteCountryCommand>
    {
        public DeleteCountryValidator()
        {
            RuleFor(x => x.Id)
            .GreaterThan(0).WithMessage("Invalid country ID");
        }
    }
}
