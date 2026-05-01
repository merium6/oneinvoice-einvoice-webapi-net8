using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Features.SubMenus.Commands.Create;

public class CreateSubMenuValidator : AbstractValidator<CreateSubMenuCommand>
{
    public CreateSubMenuValidator()
    {
        RuleFor(x => x.MenuId)
            .GreaterThan(0).WithMessage("MenuId must be greater than zero.");

        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("SubMenu name is required")
            .MaximumLength(100).WithMessage("SubMenu name cannot exceed 100 characters");

        RuleFor(x => x.Path)
            .NotEmpty().WithMessage("SubMenu path is required");

        RuleFor(x => x.DotColor)
            .NotEmpty().WithMessage("Dot color is required");

        RuleFor(x => x.DotShadow)
            .NotEmpty().WithMessage("Dot shadow is required");
    }
}
