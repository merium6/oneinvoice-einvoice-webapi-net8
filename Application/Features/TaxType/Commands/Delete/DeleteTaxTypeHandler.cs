using Application.Abstractions.Messaging;
using Application.Features.State.Commands.Delete;
using Domain.Interfaces;
using Domain.Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Features.TaxType.Commands.Delete;

internal sealed class DeleteTaxTypeHandler : ICommandHandler<DeleteTaxTypeCommand>
{
    private readonly IUnitOfWork _unitOfWork;

    public DeleteTaxTypeHandler(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<Result> Handle(DeleteTaxTypeCommand request, CancellationToken cancellationToken)
    {
        var state = await _unitOfWork.TaxType.GetByIdAsync(request.Id);
        if (state == null)
            return Result.Failure(new Error("Taxtype.NotFound", "Taxtype not found."));

        await _unitOfWork.TaxType.DeleteAsync(request.Id);
        await _unitOfWork.SaveChangesAsync();

        return Result.Success("Taxtype deleted successfully.");
    }
}
