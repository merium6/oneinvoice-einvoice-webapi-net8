using Application.Abstractions.Messaging;
using Application.Common.Extensions;
using Application.Features.State.Queries.Get;
using AutoMapper;
using Domain.DTO.TaxType;
using Domain.Enums;
using Domain.Interfaces;
using Domain.Shared;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Features.TaxType.Queries.Get;

internal sealed class GetAllTaxTypeHandler : IQueryHandler<GetAllTaxTypeQuery, PagedResult<TaxTypeDto>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;
    public GetAllTaxTypeHandler(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<Result<PagedResult<TaxTypeDto>>> Handle(GetAllTaxTypeQuery request, CancellationToken cancellationToken)
    {
        var filter = request.Filter;
        var query = _unitOfWork.TaxType.Query();

        // ✅ 1. Apply filtering first (Reduces dataset early)
        query = query.ApplyFiltering(filter.Search, cc => cc.Code, cc => cc.Description);

        // ✅ 2. Apply sorting (Ensure default sort column is used)
        string sortColumn = !string.IsNullOrWhiteSpace(filter.SortColumn) ? filter.SortColumn : "CreatedAt";
        query = query.ApplySorting(sortColumn, (filter.SortOrder == SortOrder.Desc ? "desc" : "asc"));

        // ✅ 3. Return all results if requested (Avoids unnecessary pagination)
        if (filter.GetAllResults)
        {
            var allData = await query.ToListAsync(cancellationToken);
            var allDataDto = _mapper.Map<List<TaxTypeDto>>(allData);  
            return Result.Success(new PagedResult<TaxTypeDto>(allDataDto, 1, allData.Count, allData.Count), "All States retrieved successfully.");
        }

        // ✅ 4. Apply pagination last (Only after filtering and sorting)
        var pagedResult = await query.ApplyPaginationAsync(filter.PageNumber, filter.PageSize, cancellationToken);
        var pageResultDto = _mapper.Map<PagedResult<TaxTypeDto>>(pagedResult);
        return Result.Success(pageResultDto, "Tax Types retrieved successfully.");
    }
}
