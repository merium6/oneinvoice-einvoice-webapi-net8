using Application.Abstractions.Messaging;
using AutoMapper;
using Domain.DTO.Permission;
using Domain.Entities;
using Domain.Interfaces;
using Domain.Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Features.Permissions.Queries.Get;
internal sealed class GetPermissionByIdHandler : IQueryHandler<GetPermissionByIdQuery, PermissionDto>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;
    public GetPermissionByIdHandler(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<Result<PermissionDto>> Handle(GetPermissionByIdQuery request, CancellationToken cancellationToken)
    {
        var permission = await _unitOfWork.Permissions.GetByIdAsync(request.Id);
        if (permission == null)
            return Result.Failure<PermissionDto>(new Error("Permission.NotFound", "Permission not found."));

        var permissionDto = _mapper.Map<PermissionDto>(permission);
        return Result.Success(permissionDto, "Permission retrieved successfully.");
    }
}