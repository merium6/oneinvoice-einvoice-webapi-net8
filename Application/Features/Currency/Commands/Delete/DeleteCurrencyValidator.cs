using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Features.Currency.Commands.Delete;

public sealed class DeleteCurrencyValidator : AbstractValidator<DeleteCurrencyCommand>
{
    public DeleteCurrencyValidator()
    {
        RuleFor(x => x.Id)
            .GreaterThan(0).WithMessage("Invalid Currency ID");
    }
}
