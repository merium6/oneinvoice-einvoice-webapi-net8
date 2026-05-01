using Application.Abstractions.Messaging;
using AutoMapper;
using Domain.DTO.OrganizationDto;
using Domain.Entities;
using Domain.Interfaces;
using Domain.Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Features.Organizations.Queries.Get;
internal sealed class GetOrganizationByIdHandler : IQueryHandler<GetOrganizationByIdQuery, OrganizatonDto>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;
    public GetOrganizationByIdHandler(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<Result<OrganizatonDto>> Handle(GetOrganizationByIdQuery request, CancellationToken cancellationToken)
    {
        var organization = await _unitOfWork.Organizations.GetByIdAsync(request.Id);
        if (organization == null)
            return Result.Failure<OrganizatonDto>(new Error("Organization.NotFound", "Organization not found."));

        var ConvertDto = _mapper.Map<OrganizatonDto>(organization);
        return Result.Success(ConvertDto, "Organization retrieved successfully.");
    }
}