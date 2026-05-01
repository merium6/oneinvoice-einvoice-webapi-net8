using Application.Abstractions.Messaging;
using Domain.Entities;
using Domain.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Features.SubMenus.Commands.Create;

internal sealed class CreateSubMenuHandler : ICommandHandler<CreateSubMenuCommand>
{
    private readonly IUnitOfWork _unitOfWork;

    public CreateSubMenuHandler(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<Result> Handle(CreateSubMenuCommand request, CancellationToken cancellationToken)
    {
        var subMenu = new SubMenu
        (
            request.MenuId,
            request.Name,
            request.Path,
            request.DotColor,
            request.DotShadow
        );

        await _unitOfWork.SubMenus.AddAsync(subMenu);
        await _unitOfWork.SaveChangesAsync();

        return Result.Success(subMenu.Id, "SubMenu created successfully.");
    }
}
