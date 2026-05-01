using Application.Features.RequestUser.Command;
using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Features.Contactus
{
    public class ContactUsValidator : AbstractValidator<ContactUsCommand>
    {
        public ContactUsValidator()
        {

            RuleFor(x => x.FirstName)
                .NotEmpty().WithMessage("First Name is required.")
                .MaximumLength(255).WithMessage("First Name cannot exceed 255 characters.");

            RuleFor(x => x.LastName)
               .NotEmpty().WithMessage("Last Name is required.")
               .MaximumLength(255).WithMessage("Last Name cannot exceed 255 characters.");

            RuleFor(x => x.Email)
                .NotEmpty().WithMessage("Email is required.")
                .EmailAddress().WithMessage("Invalid email format.");

            RuleFor(x => x.PhoneNumber)
                .NotEmpty().WithMessage("Contact number is required.")
                .Matches(@"^\+?\d{7,15}$").WithMessage("Invalid contact number format.");

            RuleFor(x => x.Message)
               .NotNull().WithMessage("Message is required.")
               .MaximumLength(255).WithMessage("Message cannot exceed 255 characters.");

        }
    }
}
