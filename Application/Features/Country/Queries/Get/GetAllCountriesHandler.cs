using Application.Abstractions.Messaging;
using Application.Common.Extensions;
using Application.Features.ClassificationCode.Queries.Get;
using AutoMapper;
using Domain.DTO.Country;
using Domain.Enums;
using Domain.Interfaces;
using Domain.Shared;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Features.Country.Queries.Get;

internal sealed class GetAllCountriesHandler : IQueryHandler<GetAllCountriesQuery, PagedResult<CountryDto>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;
    public GetAllCountriesHandler(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<Result<PagedResult<CountryDto>>> Handle(GetAllCountriesQuery request, CancellationToken cancellationToken)
    {
        try
        {
            var filter = request.Filter;
            var query = _unitOfWork.Countries.Query(); // IQueryable<Organization>

            // ✅ 1. Apply filtering first (Reduces dataset early)
            query = query.ApplyFiltering(filter.Search, cc => cc.Name, cc => cc.Code);

            // ✅ 2. Apply sorting (Ensure default sort column is used)
            string sortColumn = !string.IsNullOrWhiteSpace(filter.SortColumn) ? filter.SortColumn : "CreatedAt";
            query = query.ApplySorting(sortColumn, (filter.SortOrder == SortOrder.Desc ? "desc" : "asc"));

            // ✅ 3. Return all results if requested (Avoids unnecessary pagination)
            if (filter.GetAllResults)
            {
                var allData = await query.ToListAsync(cancellationToken);
                var ConvertDto = _mapper.Map<List<CountryDto>>(allData);
                return Result.Success(new PagedResult<CountryDto>(ConvertDto, 1, allData.Count, allData.Count), "All countries retrieved successfully.");
            }

            // ✅ 4. Apply pagination last (Only after filtering and sorting)
            var pagedResult = await query.ApplyPaginationAsync(filter.PageNumber, filter.PageSize, cancellationToken);
            var pagedResultConvertDto = _mapper.Map<PagedResult<CountryDto>>(pagedResult);
            return Result.Success(pagedResultConvertDto, "Countries retrieved successfully.");
        }
        catch (Exception ex)
        {

            throw;
        }
        
    }
}
