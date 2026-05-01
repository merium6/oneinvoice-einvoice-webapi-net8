using Application.Abstractions.Messaging;
using Domain.Entities;
using Domain.Interfaces;
using Domain.Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Features.Role.Commands.Create;
internal sealed class CreateRoleHandler : ICommandHandler<CreateRoleCommand>
{
    private readonly IUnitOfWork _unitOfWork;

    public CreateRoleHandler(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<Result> Handle(CreateRoleCommand request, CancellationToken cancellationToken)
    {
        // ✅ Check if the organization exists
        var existOrganization = await _unitOfWork.Organizations.GetByIdAsync((int)request.OrganizationId);
        if (existOrganization == null)
        {
            return Result.Failure(new Error("Organization.NotFound", "The specified organization does not exist."));
        }
        // ✅ Check if role already exists
        var existingRole = await _unitOfWork.Roles.FirstOrDefaultAsync(r => r.Name == request.Name);
        if (existingRole != null)
        {
            return Result.Failure(new Error("Role.Duplicate", "A role with this name already exists."));
        }

        // ✅ Create new role
        var role = new ApplicationRole(request.Name, request.OrganizationId);

        await _unitOfWork.Roles.AddAsync(role);
        await _unitOfWork.SaveChangesAsync();

        return Result.Success(role.Id, "Role created successfully.");
    }
}