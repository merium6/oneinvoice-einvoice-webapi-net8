using Application.Abstractions.Messaging;
using Application.Common.Extensions;
using AutoMapper;
using Domain.DTO.Menu;
using Domain.Entities;
using Domain.Enums;
using Domain.Interfaces;
using Domain.Shared;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Features.SubMenus.Queries.Get;
internal sealed class GetAllSubMenusHandler : IQueryHandler<GetAllSubMenusQuery, PagedResult<SubMenuDto>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;
    public GetAllSubMenusHandler(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<Result<PagedResult<SubMenuDto>>> Handle(GetAllSubMenusQuery request, CancellationToken cancellationToken)
    {
        var filter = request.Filter;
        var query = _unitOfWork.SubMenus.Query(); // IQueryable<SubMenu>

        // ✅ 1. Apply filtering first
        query = query.ApplyFiltering(filter.Search, sm => sm.Name, sm => sm.Path);

        // ✅ 2. Apply sorting (Ensure default sort column is used)
        string sortColumn = !string.IsNullOrWhiteSpace(filter.SortColumn) ? filter.SortColumn : "CreatedAt";
        query = query.ApplySorting(sortColumn, (filter.SortOrder == SortOrder.Desc ? "desc" : "asc"));

        // ✅ 3. Return all results if requested
        if (filter.GetAllResults)
        {
            var allData = await query.ToListAsync(cancellationToken);
            var allDataDto = _mapper.Map<List<SubMenuDto>>(allData);
            return Result.Success(new PagedResult<SubMenuDto>(allDataDto, 1, allData.Count, allData.Count), "All submenus retrieved successfully.");
        }

        // ✅ 4. Apply pagination last
        var pagedResult = await query.ApplyPaginationAsync(filter.PageNumber, filter.PageSize, cancellationToken);
        var pageResultDto = _mapper.Map<PagedResult<SubMenuDto>>(pagedResult);
        return Result.Success(pageResultDto, "SubMenus retrieved successfully.");
    }
}