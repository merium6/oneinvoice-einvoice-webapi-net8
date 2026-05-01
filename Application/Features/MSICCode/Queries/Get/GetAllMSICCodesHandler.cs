using Application.Abstractions.Messaging;
using Application.Common.Extensions;
using AutoMapper;
using Domain.DTO.Company;
using Domain.DTO.MSCICode;
using Domain.Enums;
using Domain.Interfaces;
using Domain.Shared;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Features.MSICCode.Queries.Get;

internal sealed class GetAllMSICCodesHandler : IQueryHandler<GetAllMSICCodesQuery, PagedResult<MSCICodeDto>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public GetAllMSICCodesHandler(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<Result<PagedResult<MSCICodeDto>>> Handle(GetAllMSICCodesQuery request, CancellationToken cancellationToken)
    {
        var filter = request.Filter;
        var query = _unitOfWork.MSICCodes.Query(); // IQueryable<MSICCode>
        

        // ✅ 1. Apply filtering (Search in Code & Description)
        query = query.ApplyFiltering(filter.Search, m => m.Code, m => m.Description);

        // ✅ 2. Apply sorting (Default: "CreatedAt")
        string sortColumn = !string.IsNullOrWhiteSpace(filter.SortColumn) ? filter.SortColumn : "CreatedAt";
        query = query.ApplySorting(sortColumn, filter.SortOrder == SortOrder.Desc ? "desc" : "asc");

        // ✅ 3. Return all results if requested
        if (filter.GetAllResults)
        {
            var allMSICCodes = await query.ToListAsync(cancellationToken);
            var ConvertDto = _mapper.Map<List<MSCICodeDto>>(allMSICCodes);
            return Result.Success(new PagedResult<MSCICodeDto>(ConvertDto, 1, allMSICCodes.Count, allMSICCodes.Count), "All MSIC codes retrieved successfully.");
        }

        // ✅ 4. Apply pagination
        var pagedResult = await query.ApplyPaginationAsync(filter.PageNumber, filter.PageSize, cancellationToken);
        var pagedResultConvertDto = _mapper.Map<PagedResult<MSCICodeDto>>(pagedResult);
        return Result.Success(pagedResultConvertDto, "MSIC codes retrieved successfully.");
    }
}