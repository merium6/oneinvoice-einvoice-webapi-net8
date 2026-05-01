using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Features.Invoice.Queries.Get;
public sealed class ValidateTINValidator : AbstractValidator<ValidateTINQuery>
{
    public ValidateTINValidator()
    {
        // Validate TIN: 11 digits
        RuleFor(x => x.Tin)
      .NotEmpty().WithMessage("TIN is required.");
      //.Matches(@"^[A-Za-z0-9]{11,12}$").WithMessage("Invalid TIN format. TIN should be 11 or 12 alphanumeric characters.");


        // Validate ID Type: Should be one of the allowed types (NRIC, PASSPORT, BRN, ARMY)
        RuleFor(x => x.IdType)
            .NotEmpty().WithMessage("ID Type is required.")
            .Must(id => id == "NRIC" || id == "PASSPORT" || id == "BRN" || id == "ARMY")
            .WithMessage("Invalid ID Type. Valid types are NRIC, PASSPORT, BRN, or ARMY.");

        // Validate ID Value: Ensure it's not empty
        RuleFor(x => x.IdValue)
            .NotEmpty().WithMessage("ID Value is required.");

        // Validate Supplier ID: Ensure it's a positive integer (you can customize this validation as needed)
        RuleFor(x => x.SupplierId)
            .GreaterThan(0).WithMessage("Invalid Supplier ID.");
    }
}