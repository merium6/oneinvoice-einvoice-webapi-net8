using Application.Abstractions.Messaging;
using Application.Features.EInvoiceType.Commands.Create;
using Domain.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Features.PaymentMode.Commands.Create;

internal sealed class CreatePaymentModeHandler : ICommandHandler<CreatePaymentModeCommand>
{
    private readonly IUnitOfWork _unitOfWork;
    public CreatePaymentModeHandler(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }
    public async Task<Result> Handle(CreatePaymentModeCommand request, CancellationToken cancellationToken)
    {
        try
        {
            var paymentMode = new Domain.Entities.PaymentMode(
            request.name,
            request.description
        );

            await _unitOfWork.PaymentMode.AddAsync(paymentMode);
            await _unitOfWork.SaveChangesAsync();

            return Result.Success(paymentMode.Id, "Payment mode created successfully.");
        }
        catch (Exception ex)
        {

            throw;
        }

    }
}
