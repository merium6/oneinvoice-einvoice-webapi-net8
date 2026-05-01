using Application.Abstractions.Messaging;
using Domain.Interfaces;
using Domain.Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Features.SubMenus.Commands.Update;
internal sealed class UpdateSubMenuHandler : ICommandHandler<UpdateSubMenuCommand>
{
    private readonly IUnitOfWork _unitOfWork;

    public UpdateSubMenuHandler(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<Result> Handle(UpdateSubMenuCommand request, CancellationToken cancellationToken)
    {
        var subMenu = await _unitOfWork.SubMenus.GetByIdAsync(request.Id);
        if (subMenu == null)
            return Result.Failure(new Error("SubMenu.NotFound", "SubMenu not found."));

        // Use the entity method to update values
        subMenu.Update(request.MenuId, request.Name, request.Path, request.DotColor, request.DotShadow);

        _unitOfWork.SubMenus.UpdateAsync(subMenu);
        await _unitOfWork.SaveChangesAsync();

        return Result.Success("SubMenu updated successfully.");
    }
}