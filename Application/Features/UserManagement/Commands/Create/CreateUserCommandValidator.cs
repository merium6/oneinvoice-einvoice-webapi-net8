using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Features.UserManagement.Commands.Create;
public class CreateUserCommandValidator : AbstractValidator<CreateUserCommand>
{
    public CreateUserCommandValidator()
    {
        // Validate FullName
        RuleFor(x => x.FullName)
            .NotEmpty().WithMessage("Full name is required.")
            .Length(2, 100).WithMessage("Full name should be between 2 and 100 characters.");

        // Validate Email
        RuleFor(x => x.Email)
            .NotEmpty().WithMessage("Email is required.")
            .EmailAddress().WithMessage("Email must be a valid email address.");

        // Validate Password
        RuleFor(x => x.Password)
            .NotEmpty().WithMessage("Password is required.")
            .MinimumLength(8).WithMessage("Password should be at least 8 characters long.")
            .Matches("[A-Z]").WithMessage("Password should contain at least one uppercase letter.")
            .Matches("[a-z]").WithMessage("Password should contain at least one lowercase letter.")
            .Matches("[0-9]").WithMessage("Password should contain at least one number.")
            .Matches("[^a-zA-Z0-9]").WithMessage("Password should contain at least one special character.");

        // Validate Designation
        RuleFor(x => x.Designation)
            .NotEmpty().WithMessage("Designation is required.")
            .Length(2, 50).WithMessage("Designation should be between 2 and 50 characters.");

        // Validate RoleId
        RuleFor(x => x.RoleId)
            .NotEmpty().WithMessage("Role is required.");

        // Validate CompanyOrganizationPairs
        RuleForEach(x => x.CompanyOrganizationPairs).SetValidator(new CompanyOrganizationPairValidator())
            .When(x => x.CompanyOrganizationPairs != null);
    }
}

// Validator for CompanyOrganizationPair
public class CompanyOrganizationPairValidator : AbstractValidator<CompanyOrganizationPair>
{
    public CompanyOrganizationPairValidator()
    {
        RuleFor(x => x.CompanyId)
            .GreaterThan(0).WithMessage("Company ID must be greater than zero.");

        RuleFor(x => x.OrganizationId)
            .GreaterThan(0).WithMessage("Organization ID must be greater than zero.");
    }
}