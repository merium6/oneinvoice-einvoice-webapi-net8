using Application.Abstractions.Messaging;
using Domain.Interfaces;
using Domain.Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Features.MenuRole.Commands.Update;
internal sealed class UpdateMenuRoleHandler : ICommandHandler<UpdateMenuRoleCommand>
{
    private readonly IUnitOfWork _unitOfWork;

    public UpdateMenuRoleHandler(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<Result> Handle(UpdateMenuRoleCommand request, CancellationToken cancellationToken)
    {
        var menuRole = await _unitOfWork.MenuRoles.GetByIdAsync(request.Id);
        if (menuRole == null)
            return Result.Failure(new Error("MenuRole.NotFound", "Menu Role not found."));

        // Use the entity method to update values
        menuRole.UpdateDetails(request.RoleId, request.MenuId, request.SubMenuId);

        _unitOfWork.MenuRoles.Update(menuRole);
        await _unitOfWork.SaveChangesAsync();

        return Result.Success("Menu Role updated successfully."); // ✅ Success message added
    }
}