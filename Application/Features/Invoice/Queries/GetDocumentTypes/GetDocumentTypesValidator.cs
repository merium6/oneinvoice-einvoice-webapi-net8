using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Features.Invoice.Queries.GetDocumentTypes;

public sealed class GetDocumentTypesValidator : AbstractValidator<GetDocumentTypesQuery>
{
    public GetDocumentTypesValidator()
    {

        // Validate Supplier ID: Ensure it's a positive integer (you can customize this validation as needed)
        RuleFor(x => x.SupplierId)
            .GreaterThan(0).WithMessage("Invalid Supplier ID.");
    }
}
