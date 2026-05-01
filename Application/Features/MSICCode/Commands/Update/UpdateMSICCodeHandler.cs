using Application.Abstractions.Messaging;
using Domain.Interfaces;
using Domain.Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Features.MSICCode.Commands.Update;
internal sealed class UpdateMSICCodeHandler : ICommandHandler<UpdateMSICCodeCommand>
{
    private readonly IUnitOfWork _unitOfWork;

    public UpdateMSICCodeHandler(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<Result> Handle(UpdateMSICCodeCommand request, CancellationToken cancellationToken)
    {
        var msicCode = await _unitOfWork.MSICCodes.GetByIdAsync(request.Id);
        if (msicCode == null)
            return Result.Failure(new Error("MSICCode.NotFound", "MSIC Code not found."));

        // Use the entity method to update values
        msicCode.UpdateDetails(request.CategoryId, request.Code, request.Description);

        _unitOfWork.MSICCodes.Update(msicCode);
        await _unitOfWork.SaveChangesAsync();

        return Result.Success("MSIC Code updated successfully.");
    }
}