using Application.Abstractions.Messaging;
using Application.Common.Extensions;
using AutoMapper;
using Domain.DTO.Role;
using Domain.Enums;
using Domain.Interfaces;
using Domain.Shared;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Features.Role.Queries.Get;
internal sealed class GetAllRolesHandler : IQueryHandler<GetAllRolesQuery, PagedResult<ApplicationRoleDto>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;
    public GetAllRolesHandler(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<Result<PagedResult<ApplicationRoleDto>>> Handle(GetAllRolesQuery request, CancellationToken cancellationToken)
    {
        var filter = request.Filter;
        var query = _unitOfWork.Roles.Query(); // IQueryable<Role>

        // ✅ 1. Apply filtering (Search in Role Name & Description)
        query = query.ApplyFiltering(filter.Search, r => r.Name);

        // ✅ 2. Apply sorting (Default: "CreatedAt")
        string sortColumn = !string.IsNullOrWhiteSpace(filter.SortColumn) ? filter.SortColumn : "CreatedAt";
        query = query.ApplySorting(sortColumn, filter.SortOrder == SortOrder.Desc ? "desc" : "asc");

        // ✅ 3. Return all results if requested
        if (filter.GetAllResults)
        {
            var allRoles = await query.ToListAsync(cancellationToken);
            var AllRolesDto  = _mapper.Map<List<ApplicationRoleDto>>(allRoles);
            return Result.Success(new PagedResult<ApplicationRoleDto>(AllRolesDto, 1, allRoles.Count, allRoles.Count), "All roles retrieved successfully.");
        }

        // ✅ 4. Apply pagination
        var pagedResult = await query.ApplyPaginationAsync(filter.PageNumber, filter.PageSize, cancellationToken);
         var PageResultDto = _mapper.Map<PagedResult<ApplicationRoleDto>>(pagedResult); 
        return Result.Success(PageResultDto, "Roles retrieved successfully.");
    }
}