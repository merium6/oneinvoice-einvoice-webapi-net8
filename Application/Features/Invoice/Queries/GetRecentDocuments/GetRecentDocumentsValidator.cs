using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Features.Invoice.Queries.GetRecentDocuments;

public sealed class GetRecentDocumentsValidator : AbstractValidator<GetRecentDocumentsQuery>
{
    public GetRecentDocumentsValidator()
    {
        RuleFor(x => x.SupplierId)
            .GreaterThan(0).WithMessage("Invalid Supplier ID.");
    }
}
