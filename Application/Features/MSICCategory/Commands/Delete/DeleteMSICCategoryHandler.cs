using Application.Abstractions.Messaging;
using Domain.Interfaces;
using Domain.Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Features.MSICCategory.Commands.Delete;
internal sealed class DeleteMSICCategoryHandler : ICommandHandler<DeleteMSICCategoryCommand>
{
    private readonly IUnitOfWork _unitOfWork;

    public DeleteMSICCategoryHandler(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<Result> Handle(DeleteMSICCategoryCommand request, CancellationToken cancellationToken)
    {
        var msicCategory = await _unitOfWork.MSICCategories.GetByIdAsync(request.Id);
        if (msicCategory == null)
            return Result.Failure(new Error("MSICCategory.NotFound", "MSIC Category not found."));

        // ✅ Check if the MSIC Category is referenced by any MSIC Codes
        var isCategoryInUse = await _unitOfWork.MSICCodes.GetByIdAsync(request.Id);
        if (isCategoryInUse is not null)
            return Result.Failure(new Error("MSICCategory.InUse", "MSIC Category is referenced by MSIC Codes and cannot be deleted."));

        await _unitOfWork.MSICCategories.DeleteAsync(request.Id);
        await _unitOfWork.SaveChangesAsync();

        return Result.Success("MSIC Category deleted successfully.");
    }
}