using Application.Abstractions.Messaging;
using Domain.Entities;
using Domain.Interfaces;
using Domain.Shared;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Features.Menus.Commands.Create;

internal sealed class CreateMenuHandler : ICommandHandler<CreateMenuCommand>
{
    private readonly IUnitOfWork _unitOfWork;

    public CreateMenuHandler(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<Result> Handle(CreateMenuCommand request, CancellationToken cancellationToken)
    {
        var menu = new Menu(request.Name, request.Path ,request.Icon);

        await _unitOfWork.Menus.AddAsync(menu);
        await _unitOfWork.SaveChangesAsync();

        return Result.Success(menu.Id, "Menu created successfully."); // ✅ Message added
    }
}
