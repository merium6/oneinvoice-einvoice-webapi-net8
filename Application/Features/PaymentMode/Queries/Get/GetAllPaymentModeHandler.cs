using Application.Abstractions.Messaging;
using Application.Common.Extensions;
using Application.Features.EInvoiceType.Queries.Get;
using AutoMapper;
using Domain.DTO.PaymentMode;
using Domain.Enums;
using Domain.Interfaces;
using Domain.Shared;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Features.PaymentMode.Queries.Get;

internal sealed class GetAllPaymentModeHandler : IQueryHandler<GetAllPaymentModeQuery, PagedResult<PaymentModeDto>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;
    public GetAllPaymentModeHandler(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<Result<PagedResult<PaymentModeDto>>> Handle(GetAllPaymentModeQuery request, CancellationToken cancellationToken)
    {
        var filter = request.Filter;
        var query = _unitOfWork.PaymentMode.Query();

        // ✅ 1. Apply filtering first (Reduces dataset early)
        query = query.ApplyFiltering(filter.Search, cc => cc.Name, cc => cc.Description);

        // ✅ 2. Apply sorting (Ensure default sort column is used)
        string sortColumn = !string.IsNullOrWhiteSpace(filter.SortColumn) ? filter.SortColumn : "CreatedAt";
        query = query.ApplySorting(sortColumn, (filter.SortOrder == SortOrder.Desc ? "desc" : "asc"));

        // ✅ 3. Return all results if requested (Avoids unnecessary pagination)
        if (filter.GetAllResults)
        {
            var allData = await query.ToListAsync(cancellationToken);
            var AllDataDto = _mapper.Map<List<PaymentModeDto>>(allData);
            return Result.Success(new PagedResult<PaymentModeDto>(AllDataDto, 1, allData.Count, allData.Count), "All payment modes retrieved successfully.");
        }

        // ✅ 4. Apply pagination last (Only after filtering and sorting)
        var pagedResult = await query.ApplyPaginationAsync(filter.PageNumber, filter.PageSize, cancellationToken);
        var PageResultDto = _mapper.Map<PagedResult<PaymentModeDto>>(pagedResult);
        return Result.Success(PageResultDto, "Payment mode retrieved successfully.");
    }
}
