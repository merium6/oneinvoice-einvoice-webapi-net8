using Application.Features.Company.Commands.Create;
using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Features.RequestUser.Command
{
    public class RequestDemoValidator : AbstractValidator<RequestDemoCommand>
    {
        public RequestDemoValidator()
        {


            RuleFor(x => x.FullName)
                .NotEmpty().WithMessage("Full Name is required.")
                .MaximumLength(255).WithMessage("Full Name cannot exceed 255 characters.");

            RuleFor(x => x.OfficalEmail)
                .NotEmpty().WithMessage("Email is required.")
                .EmailAddress().WithMessage("Invalid email format.");

         

            RuleFor(x => x.PhoneNo)
                .NotEmpty().WithMessage("Contact number is required.")
                .Matches(@"^\+?\d{7,15}$").WithMessage("Invalid contact number format.");

            RuleFor(x => x.CompanyName)
               .NotNull().WithMessage("Company Name is required.")
               .MaximumLength(255).WithMessage("Company Name cannot exceed 255 characters.");

            RuleFor(x => x.CountryName)
             .NotNull().WithMessage("Country Name is required.")
             .MaximumLength(255).WithMessage("Country Name cannot exceed 255 characters.");

            RuleFor(x => x.
            Help)
   .NotNull().WithMessage("Help is required.")
   .MaximumLength(255).WithMessage("Help cannot exceed 255 characters.");

            RuleFor(x => x.UserRole)
   .NotNull().WithMessage("UserRole is required.")
   .MaximumLength(255).WithMessage("UserRole cannot exceed 255 characters.");
        }
    }
}
