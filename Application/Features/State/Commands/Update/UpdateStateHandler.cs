using Application.Abstractions.Messaging;
using Application.Features.EInvoiceType.Commands.Update;
using Domain.Interfaces;
using Domain.Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Features.State.Commands.Update;

internal sealed class UpdateStateHandler : ICommandHandler<UpdateStateCommand>
{
    private readonly IUnitOfWork _unitOfWork;

    public UpdateStateHandler(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<Result> Handle(UpdateStateCommand request, CancellationToken cancellationToken)
    {
        var state = await _unitOfWork.State.GetByIdAsync(request.Id);
        if (state == null)
            return Result.Failure(new Error("State.NotFound", "State not found."));

        // ✅ Use entity's update method
        state.Update(request.code, request.name, request.countryId);

        _unitOfWork.State.Update(state);
        await _unitOfWork.SaveChangesAsync();

        return Result.Success("State updated successfully.");
    }
}
