using Application.Features.Address.Commands.Create;
using Application.Features.Company.Commands.Update;
using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Features.Company.Commands.Create;
public class CreateCompanyValidator : AbstractValidator<CreateCompanyCommand>
{
    public CreateCompanyValidator()
    {
        RuleFor(x => x.OrgId)
            .GreaterThan(0).WithMessage("Organization ID must be a positive number.");

        RuleFor(x => x.MSICCodeId)
            .GreaterThan(0).WithMessage("MSIC Code ID must be a positive number.");

        RuleFor(x => x.SupplierName)
            .NotEmpty().WithMessage("Supplier name is required.")
            .MaximumLength(255).WithMessage("Supplier name cannot exceed 255 characters.");

        RuleFor(x => x.SupplierEmail)
            .NotEmpty().WithMessage("Supplier email is required.")
            .EmailAddress().WithMessage("Invalid email format.");

        //RuleFor(x => x.SupplierAddress)
        //    .NotEmpty().WithMessage("Supplier address is required.")
        //    .MaximumLength(500).WithMessage("Supplier address cannot exceed 500 characters.");

        RuleFor(x => x.SupplierContactNumber)
            .NotEmpty().WithMessage("Supplier contact number is required.")
            .Matches(@"^\+?\d{7,15}$").WithMessage("Invalid contact number format.");

        RuleFor(x => x.Address)
           .NotNull().WithMessage("Address is required.")
           .SetValidator(new AddressDtoValidator()); // Validate AddressDto
    }
}

public class AddressDtoValidator : AbstractValidator<AddressDto>
{
    public AddressDtoValidator()
    {
        RuleFor(x => x.Address1).NotEmpty().WithMessage("Address1 is required.");
        RuleFor(x => x.PostalZone).NotEmpty().WithMessage("Postal Zone is required.");
        RuleFor(x => x.CityName).NotEmpty().WithMessage("City Name is required.");
        RuleFor(x => x.StateId).GreaterThan(0).WithMessage("State ID is required.");
        RuleFor(x => x.CountryId).GreaterThan(0).WithMessage("Country ID is required.");
    }
}