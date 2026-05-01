using Application.Abstractions.Messaging;

using Application.Common.Extensions;
using Application.Features.Company.Queries.Get;
using AutoMapper;
using Domain.DTO.Buyer;
using Domain.Enums;
using Domain.Interfaces;
using Domain.Shared;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Features.Buyers.Queries.Get.GetAllBuyer
{
    public class GetAllBuyersHandler : IQueryHandler<GetAllBuyersQuery, PagedResult<BuyerDto>>
    {
        private readonly IUnitOfWork  _unitOfWork;
        private readonly IMapper _mapper;
        public GetAllBuyersHandler(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<Result<PagedResult<BuyerDto>>> Handle(GetAllBuyersQuery request, CancellationToken cancellationToken)
        {
            var filter = request.Filter;
            var query = _unitOfWork.Buyers.Query(); // IQueryable<Buyer>

            // ✅ 1. Apply filtering (Search in Buyer Name, Email, and IdentificationNumber)
            query = query.ApplyFiltering(filter.Search,
                c => c.Name,
                c => c.Email,
                c => c.IdentificationNumber);

            // ✅ 2. Apply sorting (Default: "CreatedAt")
            string sortColumn = !string.IsNullOrWhiteSpace(filter.SortColumn) ? filter.SortColumn : "CreatedAt";
            query = query.ApplySorting(sortColumn, filter.SortOrder == SortOrder.Desc ? "desc" : "asc");

            // ✅ 3. Return all results if requested
            if (filter.GetAllResults)
            {
                var AllBuyers = await query.ToListAsync(cancellationToken);
                var ConvertDto = _mapper.Map<List<BuyerDto>>(AllBuyers);
                return Result.Success(new PagedResult<BuyerDto>(ConvertDto, 1, AllBuyers.Count, AllBuyers.Count), "All Buyers retrieved successfully.");
            }

            // ✅ 4. Apply pagination
            var pagedResult = await query.ApplyPaginationAsync(filter.PageNumber, filter.PageSize, cancellationToken);
            var pagedResultConvertDto = _mapper.Map<PagedResult<BuyerDto>>(pagedResult);
            return Result.Success(pagedResultConvertDto, "Buyers retrieved successfully.");
        }
    }
}
