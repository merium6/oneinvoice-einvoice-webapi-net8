using Application.Abstractions.Messaging;
using AutoMapper;
using Domain.DTO.Menu;
using Domain.Interfaces;
using Domain.Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Features.MenuRole.Queries.Get;
internal sealed class GetMenuRolesByRoleIdHandler : IQueryHandler<GetMenuRolesByRoleIdQuery, List<MenuRoleDto>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;
    public GetMenuRolesByRoleIdHandler(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<Result<List<MenuRoleDto>>> Handle(GetMenuRolesByRoleIdQuery request, CancellationToken cancellationToken)
    {
        var menuRoles = await _unitOfWork.MenuRoles.GetByRoleIdAsync(request.RoleId);

        if (menuRoles == null || menuRoles.Count == 0)
            return Result.Failure<List<MenuRoleDto>>(new Error("MenuRoles.NotFound", "No Menu Roles found for the given Role ID."));

        var menuRoleDto = _mapper.Map<List<MenuRoleDto>>(menuRoles);
        return Result.Success(menuRoleDto, "Menu Roles retrieved successfully.");
    }
}