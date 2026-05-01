using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Features.EInvoiceType.Commands.Create
{
    public class CreateEInvoiceTypeValidator : AbstractValidator<CreateEInvoiceTypeCommand>
    {
        public CreateEInvoiceTypeValidator()
        {
            RuleFor(x => x.code)
                .NotEmpty().WithMessage("code is required")
                .MaximumLength(50).WithMessage("Code name can not exceed 50 characters");


            RuleFor(x => x.description)
                .MaximumLength(250).WithMessage("Description can not exceed 250 characters");
        }
    }
}
