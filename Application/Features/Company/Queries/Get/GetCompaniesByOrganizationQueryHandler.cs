using Application.Abstractions.Messaging;
using AutoMapper;
using Domain.DTO.Company;
using Domain.Interfaces;
using Domain.Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Features.Company.Queries.Get;
internal sealed class GetCompaniesByOrganizationQueryHandler : IQueryHandler<GetCompaniesByOrganizationQuery, List<CompanyDto>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;
    public GetCompaniesByOrganizationQueryHandler(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<Result<List<CompanyDto>>> Handle(GetCompaniesByOrganizationQuery request, CancellationToken cancellationToken)
    {
        // 🔹 Fetch Companies based on Organization ID
        var companies = await _unitOfWork.Companies.GetByOrganizationIdAsync(request.OrganizationId);
         var companyDto = _mapper.Map<List<CompanyDto>>(companies);
        return companyDto.Any()
            ? Result.Success(companyDto)
            : Result.Failure<List<CompanyDto>>(new Error("Company.NotFound", "No companies found for the given organization ID."));
    }
}