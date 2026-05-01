using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Features.Invoice.Queries.GetDocumentTypeById;

public sealed class GetDocumentTypeByIdValidator : AbstractValidator<GetDocumentTypeByIdQuery>
{
    public GetDocumentTypeByIdValidator()
    {

        // Validate ID Value: Ensure it's not empty
        RuleFor(x => x.DocumentTypeId)
            .NotEmpty().WithMessage("ID Value is required.");

        // Validate Supplier ID: Ensure it's a positive integer (you can customize this validation as needed)
        RuleFor(x => x.SupplierId)
            .GreaterThan(0).WithMessage("Invalid Supplier ID.");
    }
}
