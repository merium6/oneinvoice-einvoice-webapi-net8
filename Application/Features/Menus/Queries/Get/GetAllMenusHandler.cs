using Application.Abstractions.Messaging;
using Application.Common.Extensions;
using AutoMapper;
using Domain.DTO.Menu;
using Domain.DTO.Permission;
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

namespace Application.Features.Menus.Queries.Get;

//internal sealed class GetAllMenusHandler : IQueryHandler<GetAllMenusQuery, List<Menu>>
//{
//    private readonly IUnitOfWork _unitOfWork;

//    public GetAllMenusHandler(IUnitOfWork unitOfWork)
//    {
//        _unitOfWork = unitOfWork;
//    }

//    public async Task<Result<List<Menu>>> Handle(GetAllMenusQuery request, CancellationToken cancellationToken)
//    {
//        var menus = await _unitOfWork.Menus.GetAllAsync();
//        if (menus == null || menus.Count == 0)
//            return Result.Failure<List<Menu>>(new Error("Menu.Empty", "No menus found."));

//        return Result.Success(menus, "Menus retrieved successfully.");
//    }
//}


internal sealed class GetAllMenusHandler : IQueryHandler<GetAllMenusQuery, PagedResult<MenuDto>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;
    public GetAllMenusHandler(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<Result<PagedResult<MenuDto>>> Handle(GetAllMenusQuery request, CancellationToken cancellationToken)
    {       
        var filter = request.Filter;
        var query = _unitOfWork.Menus.Query(); // IQueryable<Menu>

        // ✅ 1. Apply filtering first (Reduces dataset early)
        query = query.ApplyFiltering(filter.Search, m => m.Name, m => m.Path);

        // ✅ 2. Apply sorting (Ensure default sort column is used)
        string sortColumn = !string.IsNullOrWhiteSpace(filter.SortColumn) ? filter.SortColumn : "CreatedAt";
        // Apply sorting (Only one column)
        query = query.ApplySorting(sortColumn, (filter.SortOrder == SortOrder.Desc ? "desc" : "asc"));

        // ✅ 3. Return all results if requested (Avoids unnecessary pagination)
        if (filter.GetAllResults)
        {
            var allData = await query.ToListAsync(cancellationToken);
            var AllDataDto = _mapper.Map<List<MenuDto>>(allData);
            return Result.Success(new PagedResult<MenuDto>(AllDataDto, 1, allData.Count, allData.Count), "All menus retrieved successfully.");
        }
        // ✅ 4. Apply pagination last (Only after filtering and sorting)
        var pagedResult = await query.ApplyPaginationAsync(filter.PageNumber, filter.PageSize, cancellationToken);
        var PageResultDto = _mapper.Map<PagedResult<MenuDto>>(pagedResult);
        return Result.Success(PageResultDto, "Menus retrieved successfully.");
    }
}
