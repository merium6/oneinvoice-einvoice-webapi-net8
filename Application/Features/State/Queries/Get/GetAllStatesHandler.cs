using Application.Abstractions.Messaging;
using Application.Common.Extensions;
using Application.Features.EInvoiceType.Queries.Get;
using AutoMapper;
using Domain.DTO.State;
using Domain.Enums;
using Domain.Interfaces;
using Domain.Shared;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Features.State.Queries.Get
{
    internal sealed class GetAllStatesHandler : IQueryHandler<GetAllStatesQuery, PagedResult<StateDto>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        public GetAllStatesHandler(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<Result<PagedResult<StateDto>>> Handle(GetAllStatesQuery request, CancellationToken cancellationToken)
        {
            var filter = request.Filter;
            var query = _unitOfWork.State.Query();

            // ✅ 1. Apply filtering first (Reduces dataset early)
            query = query.ApplyFiltering(filter.Search, cc => cc.Code, cc => cc.Name);

            // ✅ 2. Apply sorting (Ensure default sort column is used)
            string sortColumn = !string.IsNullOrWhiteSpace(filter.SortColumn) ? filter.SortColumn : "CreatedAt";
            query = query.ApplySorting(sortColumn, (filter.SortOrder == SortOrder.Desc ? "desc" : "asc"));

            // ✅ 3. Return all results if requested (Avoids unnecessary pagination)
            if (filter.GetAllResults)
            {
                var allData = await query.ToListAsync(cancellationToken);
                var allDataDto = _mapper.Map<List<StateDto>>(allData);
                return Result.Success(new PagedResult<StateDto>(allDataDto, 1, allData.Count, allData.Count), "All States retrieved successfully.");
            }

            // ✅ 4. Apply pagination last (Only after filtering and sorting)
            var pagedResult = await query.ApplyPaginationAsync(filter.PageNumber, filter.PageSize, cancellationToken);
            var PagedResultDto = _mapper.Map<PagedResult<StateDto>>(pagedResult);   
            return Result.Success(PagedResultDto, "States retrieved successfully.");
        }
    }
}
