using Application.Abstractions.Messaging;
using Application.Features.EInvoiceType.Commands.Delete;
using Domain.Interfaces;
using Domain.Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Features.State.Commands.Delete;

internal sealed class DeleteStateHandler : ICommandHandler<DeleteStateCommand>
{
    private readonly IUnitOfWork _unitOfWork;

    public DeleteStateHandler(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<Result> Handle(DeleteStateCommand request, CancellationToken cancellationToken)
    {
        var state = await _unitOfWork.State.GetByIdAsync(request.Id);
        if (state == null)
            return Result.Failure(new Error("State.NotFound", "State not found."));

        await _unitOfWork.State.DeleteAsync(request.Id);
        await _unitOfWork.SaveChangesAsync();

        return Result.Success("State deleted successfully.");
    }
}
