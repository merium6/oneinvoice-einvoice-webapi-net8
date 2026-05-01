using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Features.EInvoiceType.Commands.Delete
{
    public sealed class DeleteEInvoiceTypeValidator : AbstractValidator<DeleteEInvoiceTypeCommand>
    {
        public DeleteEInvoiceTypeValidator()
        {
            RuleFor(x => x.id)
            .GreaterThan(0).WithMessage("Invalid EInvoice type ID");
        }
    }
}
