using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Features.Invoice.Commands.CancelDocument;

public sealed class CancelDocumentValidator : AbstractValidator<CancelDocumentCommand>
{
    public CancelDocumentValidator()
    {
        RuleFor(x => x.documentId)
            .NotEmpty().WithMessage("userID Value is required.");

        RuleFor(x => x.reason)
            .NotEmpty().WithMessage("Reason is required")
            .MaximumLength(50).WithMessage("Reason cannot exceed 250 characters");
    }
}
