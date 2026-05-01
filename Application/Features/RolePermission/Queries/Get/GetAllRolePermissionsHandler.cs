using Application.Abstractions.Messaging;
using Application.Common.Extensions;
using Domain.Enums;
using Domain.Interfaces;
using Domain.Shared;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Features.RolePermission.Queries.Get;
internal sealed class GetAllRolePermissionsHandler : IQueryHandler<GetAllRolePermissionsQuery, PagedResult<Domain.Entities.RolePermission>>
{
    private readonly IUnitOfWork _unitOfWork;

    public GetAllRolePermissionsHandler(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<Result<PagedResult<Domain.Entities.RolePermission>>> Handle(GetAllRolePermissionsQuery request, CancellationToken cancellationToken)
    {
        var filter = request.Filter;
        var query = _unitOfWork.RolePermissions.Query(); // IQueryable<RolePermission>

        // ✅ 1. Apply filtering (Search in Role Name & Permission Name)
        query = query.ApplyFiltering(filter.Search, rp => rp.Role.Name, rp => rp.Permission.Name);

        // ✅ 2. Apply sorting (Default: "CreatedAt")
        string sortColumn = !string.IsNullOrWhiteSpace(filter.SortColumn) ? filter.SortColumn : "CreatedAt";
        query = query.ApplySorting(sortColumn, filter.SortOrder == SortOrder.Desc ? "desc" : "asc");

        // ✅ 3. Return all results if requested
        if (filter.GetAllResults)
        {
            var allRolePermissions = await query.ToListAsync(cancellationToken);
            return Result.Success(new PagedResult<Domain.Entities.RolePermission>(allRolePermissions, 1, allRolePermissions.Count, allRolePermissions.Count), "All role permissions retrieved successfully.");
        }

        // ✅ 4. Apply pagination
        var pagedResult = await query.ApplyPaginationAsync(filter.PageNumber, filter.PageSize, cancellationToken);

        return Result.Success(pagedResult, "Role permissions retrieved successfully.");
    }
}