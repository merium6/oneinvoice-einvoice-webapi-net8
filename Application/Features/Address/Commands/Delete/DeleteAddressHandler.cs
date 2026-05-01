using Application.Abstractions.Messaging;
using Application.Features.ClassificationCode.Commands.Delete;
using Domain.Interfaces;
using Domain.Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Features.Address.Commands.Delete;

internal sealed class DeleteAddressHandler : ICommandHandler<DeleteAddressCommand>
{
    private readonly IUnitOfWork _unitOfWork;

    public DeleteAddressHandler(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<Result> Handle(DeleteAddressCommand request, CancellationToken cancellationToken)
    {
        var address = await _unitOfWork.Address.GetByIdAsync(request.Id);
        if (address == null)
            return Result.Failure(new Error("Address.NotFound", "Address not found."));

        await _unitOfWork.Address.DeleteAsync(request.Id);
        await _unitOfWork.SaveChangesAsync();

        return Result.Success("Address deleted successfully.");
    }
}
