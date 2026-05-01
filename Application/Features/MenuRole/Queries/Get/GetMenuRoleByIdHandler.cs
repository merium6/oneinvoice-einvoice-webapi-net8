using Application.Abstractions.Messaging;
using AutoMapper;
using Domain.DTO.Menu;
using Domain.DTO.Permission;
using Domain.Interfaces;
using Domain.Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Features.MenuRole.Queries.Get;
internal sealed class GetMenuRoleByIdHandler : IQueryHandler<GetMenuRoleByIdQuery,MenuRoleDto>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;
    public GetMenuRoleByIdHandler(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<Result<MenuRoleDto>> Handle(GetMenuRoleByIdQuery request, CancellationToken cancellationToken)
    {
        var menuRole = await _unitOfWork.MenuRoles.GetByIdAsync(request.Id);

        if (menuRole == null)
            return Result.Failure<MenuRoleDto>(new Error("MenuRole.NotFound", "Menu Role not found."));

        var AllDataDto = _mapper.Map<MenuRoleDto>(menuRole);
        return Result.Success(AllDataDto, "Menu Role retrieved successfully.");
    }
}