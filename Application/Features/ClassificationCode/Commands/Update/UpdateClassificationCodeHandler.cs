using Application.Abstractions.Messaging;
using Application.Features.Organizations.Commands.Update;
using Domain.Interfaces;
using Domain.Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Features.ClassificationCode.Commands.Update;

internal sealed class UpdateClassificationCodeHandler : ICommandHandler<UpdateClassificationCodeCommand>
{
    private readonly IUnitOfWork _unitOfWork;

    public UpdateClassificationCodeHandler(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<Result> Handle(UpdateClassificationCodeCommand request, CancellationToken cancellationToken)
    {
        var classificationCode = await _unitOfWork.ClassificationCode.GetByIdAsync(request.id);
        if (classificationCode == null)
            return Result.Failure(new Error("ClassificationCode.NotFound", "ClassificationCode not found."));

        // ✅ Use entity's update method
        classificationCode.Update(request.code, request.description);

        _unitOfWork.ClassificationCode.Update(classificationCode);
        await _unitOfWork.SaveChangesAsync();

        return Result.Success("ClassificationCode updated successfully.");
    }
}
