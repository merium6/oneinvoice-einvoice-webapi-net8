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
internal sealed class GetCompaniesByRoleQueryHandler : IQueryHandler<GetCompaniesByRoleQuery, List<CompanyDto>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper  _mapper;
    public GetCompaniesByRoleQueryHandler(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<Result<List<CompanyDto>>> Handle(GetCompaniesByRoleQuery request, CancellationToken cancellationToken)
    {
        var role = await _unitOfWork.Roles.FirstOrDefaultAsync(r => r.Id == request.RoleId);
        if (role == null)
            return Result.Failure<List<CompanyDto>>(new Error("Role.NotFound", "No role found for the given role ID."));

        // 🔹 Check if OrganizationId is NULL
        if (!role.OrganizationId.HasValue)
            return Result.Failure<List<CompanyDto>>(new Error("Role.MissingOrganization", "The role is not associated with any organization."));

        // 🔹 Get Companies based on Organization ID
        var companies = await _unitOfWork.Companies.GetByOrganizationIdAsync(role.OrganizationId.Value);
        var CompaniesDto = _mapper.Map<List<CompanyDto>>(companies);
        return CompaniesDto.Any()
            ? Result.Success(CompaniesDto)
            : Result.Failure<List<CompanyDto>>(new Error("Company.NotFound", "No companies found for the given role ID."));
    }
}