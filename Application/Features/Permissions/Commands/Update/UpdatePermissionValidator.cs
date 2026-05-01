using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Features.Permissions.Commands.Update;
public sealed class UpdatePermissionValidator : AbstractValidator<UpdatePermissionCommand>
{
    public UpdatePermissionValidator()
    {
        RuleFor(x => x.Id)
            .NotEmpty().WithMessage("Invalid Permission ID.");

        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("Permission name is required.")
            .MaximumLength(100).WithMessage("Permission name cannot exceed 100 characters.");

        RuleFor(x => x.ApiEndpoint)
            .NotEmpty().WithMessage("API endpoint is required.")
            .MaximumLength(255).WithMessage("API endpoint cannot exceed 255 characters.");

        RuleFor(x => x.MenuId)
            .GreaterThan(0).When(x => x.MenuId.HasValue)
            .WithMessage("Menu ID must be greater than zero");

        RuleFor(x => x.SubMenuId)
            .GreaterThan(0).When(x => x.SubMenuId.HasValue)
            .WithMessage("SubMenu ID must be greater than zero");
    }
}