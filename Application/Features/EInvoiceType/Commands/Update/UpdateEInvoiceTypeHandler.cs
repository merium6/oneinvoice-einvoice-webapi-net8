using Application.Abstractions.Messaging;
using Application.Features.ClassificationCode.Commands.Update;
using Domain.Interfaces;
using Domain.Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Features.EInvoiceType.Commands.Update;

internal sealed class UpdateEInvoiceTypeHandler : ICommandHandler<UpdateEInvoiceTypeCommand>
{
    private readonly IUnitOfWork _unitOfWork;

    public UpdateEInvoiceTypeHandler(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<Result> Handle(UpdateEInvoiceTypeCommand request, CancellationToken cancellationToken)
    {
        var eInvoiceType = await _unitOfWork.EInvoiceType.GetByIdAsync(request.id);
        if (eInvoiceType == null)
            return Result.Failure(new Error("EInvoiceType.NotFound", "EInvoice Type not found."));

        // ✅ Use entity's update method
        eInvoiceType.Update(request.code, request.description);

        _unitOfWork.EInvoiceType.Update(eInvoiceType);
        await _unitOfWork.SaveChangesAsync();

        return Result.Success("EInvoice type updated successfully.");
    }
}
