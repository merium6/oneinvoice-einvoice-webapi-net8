using Application.Abstractions.Messaging;
using Domain.Interfaces;
using Domain.Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Features.RolePermission.Queries.Get;
internal sealed class GetRolePermissionsByRoleIdHandler : IQueryHandler<GetRolePermissionsByRoleIdQuery, List<Domain.Entities.RolePermission>>
{
    private readonly IUnitOfWork _unitOfWork;

    public GetRolePermissionsByRoleIdHandler(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<Result<List<Domain.Entities.RolePermission>>> Handle(GetRolePermissionsByRoleIdQuery request, CancellationToken cancellationToken)
    {
        var rolePermissions = await _unitOfWork.RolePermissions.GetByRoleIdAsync(request.RoleId);

        if (!rolePermissions.Any())
            return Result.Failure<List<Domain.Entities.RolePermission>>(new Error("RolePermissions.NotFound", "No role permissions found for this role."));

        return Result.Success(rolePermissions, "Role permissions retrieved successfully.");
    }
}