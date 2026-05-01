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
internal sealed class GetCompanyByIdHandler : IQueryHandler<GetCompanyByIdQuery, CompanyDto>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;
    public GetCompanyByIdHandler(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<Result<CompanyDto>> Handle(GetCompanyByIdQuery request, CancellationToken cancellationToken)
    {
        var company = await _unitOfWork.Companies.GetByIdAsync(request.Id);

        if (company == null)
            return Result.Failure<CompanyDto>(new Error("Company.NotFound", "Company not found."));

        var CompanyDto = _mapper.Map<CompanyDto>(company);
        return Result.Success(CompanyDto, "Company retrieved successfully.");
    }
}