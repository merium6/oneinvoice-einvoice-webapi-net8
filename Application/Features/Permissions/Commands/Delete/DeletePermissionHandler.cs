using Application.Abstractions.Messaging;
using Domain.Interfaces;
using Domain.Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Features.Permissions.Commands.Delete;
internal sealed class DeletePermissionHandler : ICommandHandler<DeletePermissionCommand>
{
    private readonly IUnitOfWork _unitOfWork;

    public DeletePermissionHandler(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<Result> Handle(DeletePermissionCommand request, CancellationToken cancellationToken)
    {
        var permission = await _unitOfWork.Permissions.GetByIdAsync(request.Id);
        if (permission == null)
            return Result.Failure(new Error("Permission.NotFound", "Permission not found."));

        await _unitOfWork.Permissions.DeleteAsync(request.Id);
        await _unitOfWork.SaveChangesAsync();

        return Result.Success("Permission deleted successfully.");
    }
}