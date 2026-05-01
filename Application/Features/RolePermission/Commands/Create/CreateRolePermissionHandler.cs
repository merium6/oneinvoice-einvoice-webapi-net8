using Application.Abstractions.Messaging;
using Domain.Interfaces;
using Domain.Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Features.RolePermission.Commands.Create;
internal sealed class CreateRolePermissionHandler : ICommandHandler<CreateRolePermissionCommand>
{
    private readonly IUnitOfWork _unitOfWork;

    public CreateRolePermissionHandler(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<Result> Handle(CreateRolePermissionCommand request, CancellationToken cancellationToken)
    {
        var roleExists = await _unitOfWork.Roles.GetByIdAsync(request.RoleId);
        if (roleExists is null)
        {
            return Result.Failure(new Error("Role.NotFound", "Role not found."));
        }

        var permissionExists = await _unitOfWork.Permissions.GetByIdAsync(request.PermissionId);
        if (permissionExists is null)
        {
            return Result.Failure(new Error("Permission.NotFound", "Permission not found."));
        }

        var existingRolePermission = await _unitOfWork.RolePermissions
            .FirstOrDefaultAsync(rp => rp.RoleId == request.RoleId && rp.PermissionId == request.PermissionId);

        if (existingRolePermission is not null)
        {
            return Result.Failure(new Error("RolePermission.AlreadyExists", "RolePermission already exists."));
        }

        var rolePermission = new Domain.Entities.RolePermission(request.RoleId, request.PermissionId);

        await _unitOfWork.RolePermissions.AddAsync(rolePermission);
        await _unitOfWork.SaveChangesAsync();

        return Result.Success(rolePermission.Id, "RolePermission created successfully.");
    }
}