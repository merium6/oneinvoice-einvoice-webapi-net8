using Application.Abstractions.Messaging;
using Domain.Interfaces;
using Domain.Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Features.MSICCategory.Commands.Update;
internal sealed class UpdateMSICCategoryHandler : ICommandHandler<UpdateMSICCategoryCommand>
{
    private readonly IUnitOfWork _unitOfWork;

    public UpdateMSICCategoryHandler(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<Result> Handle(UpdateMSICCategoryCommand request, CancellationToken cancellationToken)
    {
        var msicCategory = await _unitOfWork.MSICCategories.GetByIdAsync(request.Id);
        if (msicCategory == null)
            return Result.Failure(new Error("MSICCategory.NotFound", "MSIC Category not found."));

        // Use the entity method to update values
        msicCategory.UpdateDetails(request.Code, request.Description);

        _unitOfWork.MSICCategories.Update(msicCategory);
        await _unitOfWork.SaveChangesAsync();

        return Result.Success("MSIC Category updated successfully."); // ✅ Success message added
    }
}