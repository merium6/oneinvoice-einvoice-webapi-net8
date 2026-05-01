using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Features.SubMenus.Commands.Delete;
public sealed class DeleteSubMenuValidator : AbstractValidator<DeleteSubMenuCommand>
{
    public DeleteSubMenuValidator()
    {
        RuleFor(x => x.Id)
            .GreaterThan(0).WithMessage("Invalid SubMenu ID.");
    }
}