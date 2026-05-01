using Application.Abstractions.Messaging;
using Application.Features.EInvoiceType.Commands.Update;
using Domain.Interfaces;
using Domain.Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Features.PaymentMode.Commands.Update;

internal sealed class UpdatePaymentModeHandler : ICommandHandler<UpdatePaymentModeCommand>
{
    private readonly IUnitOfWork _unitOfWork;

    public UpdatePaymentModeHandler(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<Result> Handle(UpdatePaymentModeCommand request, CancellationToken cancellationToken)
    {
        var paymentMode = await _unitOfWork.PaymentMode.GetByIdAsync(request.Id);
        if (paymentMode == null)
            return Result.Failure(new Error("PaymentMode.NotFound", "Payment mode Type not found."));

        // ✅ Use entity's update method
        paymentMode.Update(request.description, request.name);

        _unitOfWork.PaymentMode.Update(paymentMode);
        await _unitOfWork.SaveChangesAsync();

        return Result.Success("Payment mode updated successfully.");
    }
}
