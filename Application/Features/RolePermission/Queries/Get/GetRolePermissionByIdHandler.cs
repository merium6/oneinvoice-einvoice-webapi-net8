using Application.Abstractions.Messaging;
using Domain.Interfaces;
using Domain.Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Features.RolePermission.Queries.Get;
internal sealed class GetRolePermissionByIdHandler : IQueryHandler<GetRolePermissionByIdQuery, Domain.Entities.RolePermission>
{
    private readonly IUnitOfWork _unitOfWork;

    public GetRolePermissionByIdHandler(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<Result<Domain.Entities.RolePermission>> Handle(GetRolePermissionByIdQuery request, CancellationToken cancellationToken)
    {
        var rolePermission = await _unitOfWork.RolePermissions.GetByIdAsync(request.Id);

        if (rolePermission == null)
            return Result.Failure<Domain.Entities.RolePermission>(new Error("RolePermission.NotFound", "Role permission not found."));

        return Result.Success(rolePermission, "Role permission retrieved successfully.");
    }
}