using Application.Abstractions.Messaging;
using Application.Common.Extensions;
using AutoMapper;
using Domain.DTO.Menu;
using Domain.DTO.Permission;
using Domain.Enums;
using Domain.Interfaces;
using Domain.Shared;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Features.MenuRole.Queries.Get;
internal sealed class GetAllMenuRolesHandler : IQueryHandler<GetAllMenuRolesQuery, PagedResult<MenuRoleDto>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;
    public GetAllMenuRolesHandler(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<Result<PagedResult<MenuRoleDto>>> Handle(GetAllMenuRolesQuery request, CancellationToken cancellationToken)
    {
        var filter = request.Filter;
        var query = _unitOfWork.MenuRoles.Query(); // IQueryable<MenuRole>
       
        // ✅ 1. Apply filtering (Search in Role Name, Menu Name, and SubMenu Name)
        query = query.ApplyFiltering(filter.Search,
            mr => mr.Role.Name,
            mr => mr.Menu.Name,
            mr => mr.SubMenu != null ? mr.SubMenu.Name : "");

        // ✅ 2. Apply sorting (Default: "CreatedAt")
        string sortColumn = !string.IsNullOrWhiteSpace(filter.SortColumn) ? filter.SortColumn : "CreatedAt";
        query = query.ApplySorting(sortColumn, filter.SortOrder == SortOrder.Desc ? "desc" : "asc");

        // ✅ 3. Return all results if requested
        if (filter.GetAllResults)
        {
            var allMenuRoles = await query.ToListAsync(cancellationToken);
            var AllMenuDto = _mapper.Map<List<MenuRoleDto>>(allMenuRoles);
            return Result.Success(new PagedResult<MenuRoleDto>(AllMenuDto, 1, allMenuRoles.Count, allMenuRoles.Count), "All menu roles retrieved successfully.");
        }

        // ✅ 4. Apply pagination
        var pagedResult = await query.ApplyPaginationAsync(filter.PageNumber, filter.PageSize, cancellationToken);
        var PageResultDto = _mapper.Map<PagedResult<MenuRoleDto>>(pagedResult);
        return Result.Success(PageResultDto, "Menu roles retrieved successfully.");
    }
}