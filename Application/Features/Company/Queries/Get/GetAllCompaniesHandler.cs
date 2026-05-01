using Application.Abstractions.Messaging;
using Application.Common.Extensions;
using AutoMapper;
using Domain.DTO.Company;
using Domain.DTO.EInvoiceTypeDto;
using Domain.Enums;
using Domain.Interfaces;
using Domain.Shared;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Features.Company.Queries.Get;
internal sealed class GetAllCompaniesHandler : IQueryHandler<GetAllCompaniesQuery, PagedResult<CompanyDto>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;
    public GetAllCompaniesHandler(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<Result<PagedResult<CompanyDto>>> Handle(GetAllCompaniesQuery request, CancellationToken cancellationToken)
    {
        var filter = request.Filter;
        var query = _unitOfWork.Companies.Query(); // IQueryable<Company>

        // ✅ 1. Apply filtering (Search in Company Name, Email, and Business Activity)
        query = query.ApplyFiltering(filter.Search,
            c => c.SupplierName,
            c => c.SupplierEmail,
            c => c.SupplierBusinessActivity);

        // ✅ 2. Apply sorting (Default: "CreatedAt")
        string sortColumn = !string.IsNullOrWhiteSpace(filter.SortColumn) ? filter.SortColumn : "CreatedAt";
        query = query.ApplySorting(sortColumn, filter.SortOrder == SortOrder.Desc ? "desc" : "asc");

        // ✅ 3. Return all results if requested
        if (filter.GetAllResults)
        {
            var allCompanies = await query.ToListAsync(cancellationToken);
            var ConvertDto = _mapper.Map<List<CompanyDto>>(allCompanies);
            return Result.Success(new PagedResult<CompanyDto>(ConvertDto, 1, allCompanies.Count, allCompanies.Count), "All companies retrieved successfully.");
        }

        // ✅ 4. Apply pagination
        var pagedResult = await query.ApplyPaginationAsync(filter.PageNumber, filter.PageSize, cancellationToken);
        var pagedResultConvertDto = _mapper.Map<PagedResult<CompanyDto>>(pagedResult);
        return Result.Success(pagedResultConvertDto, "Companies retrieved successfully.");
    }
}