using Application.Abstractions.Messaging;
using Application.Common.Extensions;
using Application.Features.ClassificationCode.Queries.Get;
using AutoMapper;
using Domain.DTO.EInvoiceTypeDto;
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

namespace Application.Features.EInvoiceType.Queries.Get;

internal sealed class GetAllEInvoiceTypeHandler : IQueryHandler<GetAllEInvoiceTypeQuery, PagedResult<EinvoiceTypeDto>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;
    public GetAllEInvoiceTypeHandler(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<Result<PagedResult<EinvoiceTypeDto>>> Handle(GetAllEInvoiceTypeQuery request, CancellationToken cancellationToken)
    {
        var filter = request.Filter;
        var query = _unitOfWork.EInvoiceType.Query(); 

        // ✅ 1. Apply filtering first (Reduces dataset early)
        query = query.ApplyFiltering(filter.Search, cc => cc.Code, cc => cc.Description);

        // ✅ 2. Apply sorting (Ensure default sort column is used)
        string sortColumn = !string.IsNullOrWhiteSpace(filter.SortColumn) ? filter.SortColumn : "CreatedAt";
        query = query.ApplySorting(sortColumn, (filter.SortOrder == SortOrder.Desc ? "desc" : "asc"));

        // ✅ 3. Return all results if requested (Avoids unnecessary pagination)
        if (filter.GetAllResults)
        {
            var allData = await query.ToListAsync(cancellationToken);
            var ConvertDto = _mapper.Map<List<EinvoiceTypeDto>>(allData);
            return Result.Success(new PagedResult<EinvoiceTypeDto>(ConvertDto, 1, allData.Count, allData.Count), "All EInvoiceType retrieved successfully.");
        }

        // ✅ 4. Apply pagination last (Only after filtering and sorting)
        var pagedResult = await query.ApplyPaginationAsync(filter.PageNumber, filter.PageSize, cancellationToken);
        var pagedResultConvertDto = _mapper.Map<PagedResult<EinvoiceTypeDto>>(pagedResult);
        return Result.Success(pagedResultConvertDto, "Classification code retrieved successfully.");
    }
}
