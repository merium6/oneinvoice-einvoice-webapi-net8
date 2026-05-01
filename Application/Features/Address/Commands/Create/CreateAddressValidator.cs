using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Features.Address.Commands.Create;

public class CreateAddressValidator : AbstractValidator<CreateAddressCommand>
{
    public CreateAddressValidator()
    {
        RuleFor(x => x.address1)
                .NotEmpty().WithMessage("address is required")
                .MaximumLength(150).WithMessage("Address can not exceed 150 characters");

        RuleFor(x => x.address2)
            .MaximumLength(150).WithMessage("Address can not exceed 150 characters");

        RuleFor(x => x.address3)
            .MaximumLength(150).WithMessage("Address can not exceed 150 characters");
        RuleFor(x => x.postalZone)
                    .NotEmpty().WithMessage("Postal zone is required.")
                    .Matches(@"^[a-zA-Z0-9\s-]{4,10}$").WithMessage("Postal zone must be 4-10 characters and can contain letters, numbers, spaces, and dashes.");


        RuleFor(x => x.cityName)
            .NotEmpty().WithMessage("City name is required.")
            .MaximumLength(100).WithMessage("City name cannot exceed 100 characters.");

        RuleFor(x => x.stateId)
            .GreaterThan(0).WithMessage("State ID must be a positive number.");

        RuleFor(x => x.countryId)
            .GreaterThan(0).WithMessage("Country ID must be a positive number.");
    }
}
