using Application.Abstractions.Messaging;
using Application.Common.Extensions;
using AutoMapper;
using Domain.DTO.EInvoiceTypeDto;
using Domain.DTO.MSICCategory;
using Domain.Enums;
using Domain.Interfaces;
using Domain.Shared;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Features.MSICCategory.Queries.Get;
internal sealed class GetAllMSICCategoriesHandler : IQueryHandler<GetAllMSICCategoriesQuery, PagedResult<MSICCategoryDto>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;
    public GetAllMSICCategoriesHandler(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<Result<PagedResult<MSICCategoryDto>>> Handle(GetAllMSICCategoriesQuery request, CancellationToken cancellationToken)
    {
        var filter = request.Filter;
        var query = _unitOfWork.MSICCategories.Query(); // IQueryable<MSICCategory>

        // ✅ 1. Apply filtering (Search in Code & Description)
        query = query.ApplyFiltering(filter.Search, c => c.Code, c => c.Description);

        // ✅ 2. Apply sorting (Default: "CreatedAt")
        string sortColumn = !string.IsNullOrWhiteSpace(filter.SortColumn) ? filter.SortColumn : "CreatedAt";
        query = query.ApplySorting(sortColumn, filter.SortOrder == SortOrder.Desc ? "desc" : "asc");

        // ✅ 3. Return all results if requested
        if (filter.GetAllResults)
        {
            var allCategories = await query.ToListAsync(cancellationToken);
            var ConvertDto = _mapper.Map<List<MSICCategoryDto>>(allCategories);
            return Result.Success(new PagedResult<MSICCategoryDto>(ConvertDto, 1, allCategories.Count, allCategories.Count), "All MSIC categories retrieved successfully.");
        }

        // ✅ 4. Apply pagination
        var pagedResult = await query.ApplyPaginationAsync(filter.PageNumber, filter.PageSize, cancellationToken);
        var pagedResultConvertDto = _mapper.Map<PagedResult<MSICCategoryDto>>(pagedResult);
        return Result.Success(pagedResultConvertDto, "MSIC categories retrieved successfully.");
    }
}