using Application.Abstractions.Messaging;
using Domain.Interfaces;
using Domain.Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Features.RolePermission.Commands.Update;
internal sealed class UpdateRolePermissionHandler : ICommandHandler<UpdateRolePermissionCommand>
{
    private readonly IUnitOfWork _unitOfWork;

    public UpdateRolePermissionHandler(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<Result> Handle(UpdateRolePermissionCommand request, CancellationToken cancellationToken)
    {
        var rolePermission = await _unitOfWork.RolePermissions.GetByIdAsync(request.Id);
        if (rolePermission == null)
            return Result.Failure(new Error("RolePermission.NotFound", "Role permission not found."));

        // Update role permission details using entity method
        rolePermission.UpdatePermission(request.RoleId, request.PermissionId);
        _unitOfWork.RolePermissions.Update(rolePermission);
        await _unitOfWork.SaveChangesAsync();

        return Result.Success("Role permission updated successfully.");
    }
}