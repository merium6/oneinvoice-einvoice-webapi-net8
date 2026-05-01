using Application.Abstractions.Messaging;
using Domain.Entities;
using Domain.Interfaces;
using Domain.Shared;
using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Features.Role.Commands.Update;
internal sealed class UpdateRoleHandler : ICommandHandler<UpdateRoleCommand>
{
    private readonly IUnitOfWork _unitOfWork;

    public UpdateRoleHandler(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<Result> Handle(UpdateRoleCommand request, CancellationToken cancellationToken)
    {
        var role = await _unitOfWork.Roles.FirstOrDefaultAsync(r => r.Id == request.Id);
        if (role == null)
            return Result.Failure(new Error("Role.NotFound", "Role not found."));

        // Use the entity method to update values
        role.Update(request.Name, request.OrganizationId);

        _unitOfWork.Roles.UpdateAsync(role);
        await _unitOfWork.SaveChangesAsync();

        return Result.Success("Role updated successfully.");
    }
}
