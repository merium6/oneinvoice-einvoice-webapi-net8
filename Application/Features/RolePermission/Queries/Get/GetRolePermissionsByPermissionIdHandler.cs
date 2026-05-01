using Application.Abstractions.Messaging;
using Domain.Interfaces;
using Domain.Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Features.RolePermission.Queries.Get;
internal sealed class GetRolePermissionsByPermissionIdHandler : IQueryHandler<GetRolePermissionsByPermissionIdQuery, List<Domain.Entities.RolePermission>>
{
    private readonly IUnitOfWork _unitOfWork;

    public GetRolePermissionsByPermissionIdHandler(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<Result<List<Domain.Entities.RolePermission>>> Handle(GetRolePermissionsByPermissionIdQuery request, CancellationToken cancellationToken)
    {
        var rolePermissions = await _unitOfWork.RolePermissions.GetByPermissionIdAsync(request.PermissionId);

        if (!rolePermissions.Any())
            return Result.Failure<List<Domain.Entities.RolePermission>>(new Error("RolePermissions.NotFound", "No role permissions found for this permission."));

        return Result.Success(rolePermissions, "Role permissions retrieved successfully.");
    }
}
