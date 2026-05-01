using Application.Abstractions.Messaging;
using Domain.Interfaces;
using Domain.Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Features.SubMenus.Commands.Delete;

internal sealed class DeleteSubMenuHandler : ICommandHandler<DeleteSubMenuCommand>
{
    private readonly IUnitOfWork _unitOfWork;

    public DeleteSubMenuHandler(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<Result> Handle(DeleteSubMenuCommand request, CancellationToken cancellationToken)
    {
        var subMenu = await _unitOfWork.SubMenus.GetByIdAsync(request.Id);
        if (subMenu == null)
            return Result.Failure(new Error("SubMenu.NotFound", "SubMenu not found."));

        await _unitOfWork.SubMenus.DeleteAsync(request.Id);
        await _unitOfWork.SaveChangesAsync();

        return Result.Success("SubMenu deleted successfully.");
    }
}