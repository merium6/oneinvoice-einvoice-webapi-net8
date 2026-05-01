
using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Features.Buyers.Commands.Create
{
    internal class CreateBuyerValidator : AbstractValidator<CreateNewBuyerCommand>
    {
        public CreateBuyerValidator()
        {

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
                .SetValidator(new AddressDtoValidators()); // Validate AddressDto
        }
    }

    public class AddressDtoValidators : AbstractValidator<CreateAddressDto>
    {
        public AddressDtoValidators()
        {
            RuleFor(x => x.Address1).NotEmpty().WithMessage("Address1 is required.");
            RuleFor(x => x.PostalZone).NotEmpty().WithMessage("Postal Zone is required.");
            RuleFor(x => x.CityName).NotEmpty().WithMessage("City Name is required.");
            RuleFor(x => x.StateId).GreaterThan(0).WithMessage("State ID is required.");
            RuleFor(x => x.CountryId).GreaterThan(0).WithMessage("Country ID is required.");
        }
    }
    
    }

