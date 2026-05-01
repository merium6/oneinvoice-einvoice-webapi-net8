using Application.Abstractions.Messaging;
using Application.Features.Organizations.Commands.Delete;
using Domain.Interfaces;
using Domain.Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Features.ClassificationCode.Commands.Delete;

internal sealed class DeleteClassificationCodeHandler : ICommandHandler<DeleteClassificationCodeCommand>
{
    private readonly IUnitOfWork _unitOfWork;

    public DeleteClassificationCodeHandler(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<Result> Handle(DeleteClassificationCodeCommand request, CancellationToken cancellationToken)
    {
        var organization = await _unitOfWork.ClassificationCode.GetByIdAsync(request.Id);
        if (organization == null)
            return Result.Failure(new Error("ClassificationCode.NotFound", "ClassificationCode not found."));

        await _unitOfWork.ClassificationCode.DeleteAsync(request.Id);
        await _unitOfWork.SaveChangesAsync();

        return Result.Success("ClassificationCode deleted successfully.");
    }
}
