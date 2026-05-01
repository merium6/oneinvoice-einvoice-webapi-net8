using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Features.Currency.Commands.Update;

public sealed class UpdateCurrencyValidator : AbstractValidator<UpdateCurrencyCommand>
{
    public UpdateCurrencyValidator()
    {
        RuleFor(x => x.Id)
            .GreaterThan(0).WithMessage("Invalid Currency ID.");

        RuleFor(x => x.code)
                .NotEmpty().WithMessage("code is required")
                .MaximumLength(10).WithMessage("Currency code can not exceed 10 characters");


        RuleFor(x => x.name)
            .NotEmpty().WithMessage("Currency name is required")
            .MaximumLength(100).WithMessage("Currency name can not exceed 100 characters");

        RuleFor(x => x.symbol)
            .MaximumLength(5).WithMessage("Currency symmbol can not exceed 5 characters");
    }
}
