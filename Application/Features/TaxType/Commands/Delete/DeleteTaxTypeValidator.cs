using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Features.TaxType.Commands.Delete;

public sealed class DeleteTaxTypeValidator : AbstractValidator<DeleteTaxTypeCommand>
{
    public DeleteTaxTypeValidator()
    {
        RuleFor(x => x.Id)
            .GreaterThan(0).WithMessage("Invalid Taxtype type ID");
    }
}
