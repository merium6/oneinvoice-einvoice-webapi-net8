using Application.Abstractions.Messaging;
using Application.Features.EInvoiceType.Commands.Delete;
using Domain.Interfaces;
using Domain.Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Features.PaymentMode.Commands.Delete;

internal sealed class DeletePaymentModeHandler : ICommandHandler<DeletePaymentModeCommand>
{
    private readonly IUnitOfWork _unitOfWork;

    public DeletePaymentModeHandler(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<Result> Handle(DeletePaymentModeCommand request, CancellationToken cancellationToken)
    {
        var paymentMode = await _unitOfWork.PaymentMode.GetByIdAsync(request.Id);
        if (paymentMode == null)
            return Result.Failure(new Error("PaymentMode.NotFound", "PaymentMode not found."));

        await _unitOfWork.PaymentMode.DeleteAsync(request.Id);
        await _unitOfWork.SaveChangesAsync();

        return Result.Success("Payment mode deleted successfully.");
    }
}
