using Application.Features.Address.Commands.Create;
using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Features.Company.Commands.Update;
public sealed class UpdateCompanyValidator : AbstractValidator<UpdateCompanyCommand>
{
    public UpdateCompanyValidator()
    {
        RuleFor(x => x.Id)
            .GreaterThan(0).WithMessage("Invalid Company ID.");

        RuleFor(x => x.OrgId)
            .GreaterThan(0).WithMessage("Organization ID is required.");

        RuleFor(x => x.SupplierName)
            .NotEmpty().WithMessage("Supplier name is required.")
            .MaximumLength(200).WithMessage("Supplier name cannot exceed 200 characters.");

        RuleFor(x => x.SupplierEmail)
            .NotEmpty().WithMessage("Supplier email is required.")
            .EmailAddress().WithMessage("Invalid email format.");

        //RuleFor(x => x.SupplierAddress)
        //    .NotEmpty().WithMessage("Supplier address is required.");

        RuleFor(x => x.SupplierContactNumber)
            .NotEmpty().WithMessage("Supplier contact number is required.")
            .MaximumLength(20).WithMessage("Supplier contact number cannot exceed 20 characters.");

        RuleFor(x => x.Address)
            .NotNull().WithMessage("Address is required.")
            .SetValidator(new AddressDtoValidator()); // Validate AddressDto
    }
}

public class AddressDtoValidator : AbstractValidator<updateAddressDto>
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