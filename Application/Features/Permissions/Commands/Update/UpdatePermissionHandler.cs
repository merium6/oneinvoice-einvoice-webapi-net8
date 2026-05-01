using Application.Abstractions.Messaging;
using Domain.Interfaces;
using Domain.Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Features.Permissions.Commands.Update;

internal sealed class UpdatePermissionHandler : ICommandHandler<UpdatePermissionCommand>
{
    private readonly IUnitOfWork _unitOfWork;

    public UpdatePermissionHandler(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<Result> Handle(UpdatePermissionCommand request, CancellationToken cancellationToken)
    {
        var permission = await _unitOfWork.Permissions.GetByIdAsync(request.Id);
        if (permission == null)
            return Result.Failure(new Error("Permission.NotFound", "Permission not found."));

        // ✅ Use the Update method instead of direct property assignment
        permission.Update(request.MenuId, request.SubMenuId, request.Name, request.ApiEndpoint);

        _unitOfWork.Permissions.UpdateAsync(permission);
        await _unitOfWork.SaveChangesAsync();

        return Result.Success("Permission updated successfully.");
    }
}