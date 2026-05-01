using Application.Abstractions.Messaging;
using AutoMapper;
using Domain.DTO.Menu;
using Domain.Entities;
using Domain.Interfaces;
using Domain.Shared;
using FluentValidation.Results;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Features.Menus.Queries.Get;

internal sealed class GetMenuByIdHandler : IQueryHandler<GetMenuByIdQuery, MenuDto>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;
    public GetMenuByIdHandler(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<Result<MenuDto>> Handle(GetMenuByIdQuery request, CancellationToken cancellationToken)
    {
        var menu = await _unitOfWork.Menus.GetByIdAsync(request.Id);
        if (menu == null)
            return Result.Failure<MenuDto>(new Error("Menu.NotFound", "Menu not found."));

        var menuDto = _mapper.Map<MenuDto>(menu);
        return Result.Success(menuDto, "Menu retrieved successfully.");
    }
}
