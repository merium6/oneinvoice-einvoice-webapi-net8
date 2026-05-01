using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Features.Organizations.Commands.Update;
public sealed class UpdateOrganizationValidator : AbstractValidator<UpdateOrganizationCommand>
{
    public UpdateOrganizationValidator()
    {
        RuleFor(x => x.Id)
            .GreaterThan(0).WithMessage("Invalid Organization ID.");

        RuleFor(x => x.OrgName)
            .NotEmpty().WithMessage("Organization name is required.")
            .MaximumLength(150).WithMessage("Organization name cannot exceed 150 characters.");

        RuleFor(x => x.OrgEmail)
            .NotEmpty().WithMessage("Email is required.")
            .EmailAddress().WithMessage("Invalid email format.");

        RuleFor(x => x.OrgAddress)
            .NotEmpty().WithMessage("Organization address is required.");
    }
}