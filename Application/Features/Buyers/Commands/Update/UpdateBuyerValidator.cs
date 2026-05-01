using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Features.Buyers.Commands.Update
{
    public class UpdateBuyerValidator : AbstractValidator<UpdatedBuyerCommand>
{
    public UpdateBuyerValidator()
    {
        RuleFor(x => x.Id)
            .GreaterThan(0).WithMessage("Invalid Company ID.");

        RuleFor(x => x.SSTRegistrationNumber)
             .NotEmpty().WithMessage("Registration Number  is required.")
            .MaximumLength(200).WithMessage("Registration Number  cannot exceed 200 characters.");

            RuleFor(x => x.TIN)
            .NotEmpty().WithMessage("Tax Number is required.")
            .MaximumLength(200).WithMessage("Tax Number cannot exceed 200 characters.");

        RuleFor(x => x.Email)
            .NotEmpty().WithMessage("Buyer email is required.")
            .EmailAddress().WithMessage("Invalid email format.");

       

        RuleFor(x => x.Address)
            .NotNull().WithMessage("Address is required.")
            .SetValidator(new AddressDtoValidator()); // Validate AddressDto
    }
}

    public class AddressDtoValidator : AbstractValidator<updatedAddressDto>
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
}
