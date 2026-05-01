using Application.Abstractions.Messaging;
using Domain.Interfaces;
using Domain.Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Features.MenuRole.Commands.Delete;
internal sealed class DeleteMenuRoleHandler : ICommandHandler<DeleteMenuRoleCommand>
{
    private readonly IUnitOfWork _unitOfWork;

    public DeleteMenuRoleHandler(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<Result> Handle(DeleteMenuRoleCommand request, CancellationToken cancellationToken)
    {
        var menuRole = await _unitOfWork.MenuRoles.GetByIdAsync(request.Id);
        if (menuRole == null)
            return Result.Failure(new Error("MenuRole.NotFound", "Menu Role not found."));

        // ✅ Check if the Menu Role is in use before deletion
        var isMenuRoleInUse = await _unitOfWork.UserRoles.GetUsersByRoleIdAsync(menuRole.RoleId);
        if (isMenuRoleInUse is not null)
            return Result.Failure(new Error("MenuRole.InUse", "Menu Role is currently assigned and cannot be deleted."));

        await _unitOfWork.MenuRoles.DeleteAsync(request.Id);
        await _unitOfWork.SaveChangesAsync();

        return Result.Success("Menu Role deleted successfully.");
    }
}