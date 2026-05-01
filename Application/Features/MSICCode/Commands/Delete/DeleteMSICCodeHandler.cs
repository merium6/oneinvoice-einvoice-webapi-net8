using Application.Abstractions.Messaging;
using Domain.Interfaces;
using Domain.Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Features.MSICCode.Commands.Delete;
internal sealed class DeleteMSICCodeHandler : ICommandHandler<DeleteMSICCodeCommand>
{
    private readonly IUnitOfWork _unitOfWork;

    public DeleteMSICCodeHandler(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<Result> Handle(DeleteMSICCodeCommand request, CancellationToken cancellationToken)
    {
        // 🔹 Check if MSIC Code exists
        var msicCode = await _unitOfWork.MSICCodes.GetByIdAsync(request.Id);
        if (msicCode == null)
            return Result.Failure(new Error("MSICCode.NotFound", "MSIC Code not found."));

        // 🔹 Ensure no dependencies exist before deleting (if applicable)
        var isCodeInUse = await _unitOfWork.IsMSICCodeInUseAsync(request.Id);
        if (isCodeInUse)
            return Result.Failure(new Error("MSICCode.InUse", "MSIC Code is referenced in other records and cannot be deleted."));

        // 🔹 Remove MSIC Code
        await _unitOfWork.MSICCodes.DeleteAsync(request.Id);

        // 🔹 Save changes
        await _unitOfWork.SaveChangesAsync();

        return Result.Success("MSIC Code deleted successfully.");
    }
}