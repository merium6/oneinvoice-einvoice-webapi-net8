using Application.Abstractions.Messaging;
using Application.Common.Extensions;
using AutoMapper;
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

namespace Application.Features.Permissions.Queries.Get;
internal sealed class GetAllPermissionsHandler : IQueryHandler<GetAllPermissionsQuery, PagedResult<PermissionDto>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;
    public GetAllPermissionsHandler(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<Result<PagedResult<PermissionDto>>> Handle(GetAllPermissionsQuery request, CancellationToken cancellationToken)
    {
        var filter = request.Filter;
        var query = _unitOfWork.Permissions.Query(); // IQueryable<Permission>

        // ✅ 1. Apply filtering first (Reduce dataset early)
        query = query.ApplyFiltering(filter.Search, p => p.Name, p => p.ApiEndpoint);

        // ✅ 2. Apply sorting (Ensure default sort column is used)
        string sortColumn = !string.IsNullOrWhiteSpace(filter.SortColumn) ? filter.SortColumn : "CreatedAt";
        query = query.ApplySorting(sortColumn, (filter.SortOrder == SortOrder.Desc ? "desc" : "asc"));

        // ✅ 3. Return all results if requested (Avoid unnecessary pagination)
        if (filter.GetAllResults)
        {
            var allData = await query.ToListAsync(cancellationToken);
            var AllDataDto = _mapper.Map<List<PermissionDto>>(allData);
            return Result.Success(new PagedResult<PermissionDto>(AllDataDto, 1, allData.Count, allData.Count), "All permissions retrieved successfully.");
        }

        // ✅ 4. Apply pagination last (Only after filtering and sorting)
        var pagedResult = await query.ApplyPaginationAsync(filter.PageNumber, filter.PageSize, cancellationToken);
        var PageResultDto = _mapper.Map<PagedResult<PermissionDto>>(pagedResult);
        return Result.Success(PageResultDto, "Permissions retrieved successfully.");
    }
}