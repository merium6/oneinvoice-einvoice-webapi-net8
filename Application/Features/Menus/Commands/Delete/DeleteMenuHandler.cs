using Application.Abstractions.Messaging;
using Domain.Interfaces;
using Domain.Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Features.Menus.Commands.Delete;

internal sealed class DeleteMenuHandler : ICommandHandler<DeleteMenuCommand>
{
    private readonly IUnitOfWork _unitOfWork;

    public DeleteMenuHandler(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<Result> Handle(DeleteMenuCommand request, CancellationToken cancellationToken)
    {
        var menu = await _unitOfWork.Menus.GetByIdAsync(request.Id);
        if (menu == null)
            return Result.Failure(new Error("Menu.NotFound", "Menu not found."));

        await _unitOfWork.Menus.DeleteAsync(request.Id);
        await _unitOfWork.SaveChangesAsync();

        return Result.Success("Menu deleted successfully."); // ✅ Success message added
    }
}
