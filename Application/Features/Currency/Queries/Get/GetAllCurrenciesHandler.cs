using Application.Abstractions.Messaging;
using Application.Common.Extensions;
using Application.Features.ClassificationCode.Queries.Get;
using AutoMapper;
using Domain.DTO.Currency;
using Domain.Enums;
using Domain.Interfaces;
using Domain.Shared;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Features.Currency.Queries.Get;

internal sealed class GetAllCurrenciesHandler : IQueryHandler<GetAllCurrenciesQuery, PagedResult<CurrencyCodeDto>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public GetAllCurrenciesHandler(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<Result<PagedResult<CurrencyCodeDto>>> Handle(GetAllCurrenciesQuery request, CancellationToken cancellationToken)
    {
        var filter = request.Filter;
        var query = _unitOfWork.Currency.Query(); // IQueryable<Organization>

        // ✅ 1. Apply filtering first (Reduces dataset early)
        query = query.ApplyFiltering(filter.Search, cc => cc.Code, cc => cc.Name);

        // ✅ 2. Apply sorting (Ensure default sort column is used)
        string sortColumn = !string.IsNullOrWhiteSpace(filter.SortColumn) ? filter.SortColumn : "CreatedAt";
        query = query.ApplySorting(sortColumn, (filter.SortOrder == SortOrder.Desc ? "desc" : "asc"));

        // ✅ 3. Return all results if requested (Avoids unnecessary pagination)
        if (filter.GetAllResults)
        {
            var allData = await query.ToListAsync(cancellationToken);
            var ConvertDto = _mapper.Map<List<CurrencyCodeDto>>(allData);
            return Result.Success(new PagedResult<CurrencyCodeDto>(ConvertDto, 1, allData.Count, allData.Count), "All currencies retrieved successfully.");
        }

        // ✅ 4. Apply pagination last (Only after filtering and sorting)
        var pagedResult = await query.ApplyPaginationAsync(filter.PageNumber, filter.PageSize, cancellationToken);
        var pagedResultConvertDto = _mapper.Map<PagedResult<CurrencyCodeDto>>(pagedResult);
        return Result.Success(pagedResultConvertDto, "Currencies retrieved successfully.");
    }
}
