using Application.Abstractions.Messaging;
using Domain.Interfaces;
using Domain.Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Features.RolePermission.Commands.Delete;
internal sealed class DeleteRolePermissionHandler : ICommandHandler<DeleteRolePermissionCommand>
{
    private readonly IUnitOfWork _unitOfWork;

    public DeleteRolePermissionHandler(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<Result> Handle(DeleteRolePermissionCommand request, CancellationToken cancellationToken)
    {
        // 🔹 Check if RolePermission exists
        var rolePermission = await _unitOfWork.RolePermissions.GetByIdAsync(request.Id);
        if (rolePermission == null)
            return Result.Failure(new Error("RolePermission.NotFound", "Role permission not found."));

        // 🔹 Remove RolePermission
        await _unitOfWork.RolePermissions.DeleteAsync(request.Id);

        // 🔹 Save changes
        await _unitOfWork.SaveChangesAsync();

        return Result.Success("Role permission deleted successfully.");
    }
}