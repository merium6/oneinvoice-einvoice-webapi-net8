using Application.Abstractions.Messaging;
using Domain.Interfaces;
using Domain.Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Features.Role.Commands.Delete;
internal sealed class DeleteRoleHandler : ICommandHandler<DeleteRoleCommand>
{
    private readonly IUnitOfWork _unitOfWork;

    public DeleteRoleHandler(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<Result> Handle(DeleteRoleCommand request, CancellationToken cancellationToken)
    {
        // 🔹 Check if Role exists
        var role = await _unitOfWork.Roles.FirstOrDefaultAsync(r => r.Id == request.Id);
        if (role == null)
            return Result.Failure(new Error("Role.NotFound", "Role not found."));

        // 🔹 Check if Role is assigned to any users
        var existingUserRole = await _unitOfWork.UserRoles.FirstOrDefaultAsync(request.Id);
        if (existingUserRole != null)
            return Result.Failure(new Error("Role.Assigned", "Role is assigned to users and cannot be deleted."));

        // 🔹 Remove Role
        await _unitOfWork.Roles.DeleteAsync(request.Id);

        // 🔹 Save changes
        await _unitOfWork.SaveChangesAsync();

        return Result.Success("Role deleted successfully.");
    }
}