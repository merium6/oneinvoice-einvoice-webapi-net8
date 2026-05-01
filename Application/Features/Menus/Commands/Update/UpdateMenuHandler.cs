using Application.Abstractions.Messaging;
using Domain.Interfaces;
using Domain.Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Features.Menus.Commands.Update;

internal sealed class UpdateMenuHandler : ICommandHandler<UpdateMenuCommand>
{
    private readonly IUnitOfWork _unitOfWork;

    public UpdateMenuHandler(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<Result> Handle(UpdateMenuCommand request, CancellationToken cancellationToken)
    {
        var menu = await _unitOfWork.Menus.GetByIdAsync(request.Id);
        if (menu == null)
            return Result.Failure(new Error("Menu.NotFound", "Menu not found."));

        // Use the entity method to update values
        menu.Update(request.Name, request.Path , request.Icon);

        _unitOfWork.Menus.UpdateAsync(menu);
        await _unitOfWork.SaveChangesAsync();

        return Result.Success("Menu updated successfully."); // ✅ Success message added
    }
}