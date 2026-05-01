using Application.Abstractions.Messaging;
using AutoMapper;
using Domain.DTO.Menu;
using Domain.Entities;
using Domain.Interfaces;
using Domain.Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Features.SubMenus.Queries.Get;
internal sealed class GetSubMenuByIdHandler : IQueryHandler<GetSubMenuByIdQuery, SubMenuDto>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;
    public GetSubMenuByIdHandler(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<Result<SubMenuDto>> Handle(GetSubMenuByIdQuery request, CancellationToken cancellationToken)
    {
        var subMenu = await _unitOfWork.SubMenus.GetByIdAsync(request.Id);
        if (subMenu == null)
            return Result.Failure<SubMenuDto>(new Error("SubMenu.NotFound", "SubMenu not found."));

        var subMenuDto = _mapper.Map<SubMenuDto>(subMenu);
        return Result.Success(subMenuDto, "SubMenu retrieved successfully.");
    }
}