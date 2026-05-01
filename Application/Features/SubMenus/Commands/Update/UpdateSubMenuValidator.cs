using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Features.SubMenus.Commands.Update;
public sealed class UpdateSubMenuValidator : AbstractValidator<UpdateSubMenuCommand>
{
    public UpdateSubMenuValidator()
    {
        RuleFor(x => x.Id)
            .GreaterThan(0).WithMessage("Invalid SubMenu ID.");

        RuleFor(x => x.MenuId)
            .GreaterThan(0).WithMessage("Invalid Menu ID.");

        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("SubMenu name is required.")
            .MaximumLength(100).WithMessage("SubMenu name cannot exceed 100 characters.");

        RuleFor(x => x.Path)
            .NotEmpty().WithMessage("SubMenu path is required.");

        RuleFor(x => x.DotColor)
            .NotEmpty().WithMessage("Dot color is required.");

        RuleFor(x => x.DotShadow)
            .NotEmpty().WithMessage("Dot shadow is required.");
    }
}