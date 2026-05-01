using Application.Abstractions.Messaging;
using AutoMapper;
using Domain.DTO.Role;
using Domain.Entities;
using Domain.Interfaces;
using Domain.Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Features.Role.Queries.Get;
internal sealed class GetRoleByIdHandler : IQueryHandler<GetRoleByIdQuery, ApplicationRoleDto>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;
    public GetRoleByIdHandler(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<Result<ApplicationRoleDto>> Handle(GetRoleByIdQuery request, CancellationToken cancellationToken)
    {
        var role = await _unitOfWork.Roles.GetByIdAsync(request.Id);

        if (role == null)
            return Result.Failure<ApplicationRoleDto>(new Error("Role.NotFound", "Role not found."));

        var roleDto = _mapper.Map<ApplicationRoleDto>(role);
        return Result.Success(roleDto, "Role retrieved successfully.");
    }
}