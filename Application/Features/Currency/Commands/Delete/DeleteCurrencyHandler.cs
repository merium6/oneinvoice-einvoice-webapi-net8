using Application.Abstractions.Messaging;
using Application.Features.ClassificationCode.Commands.Delete;
using Domain.Interfaces;
using Domain.Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Features.Currency.Commands.Delete;

internal sealed class DeleteCurrencyHandler : ICommandHandler<DeleteCurrencyCommand>
{
    private readonly IUnitOfWork _unitOfWork;

    public DeleteCurrencyHandler(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<Result> Handle(DeleteCurrencyCommand request, CancellationToken cancellationToken)
    {
        var currency = await _unitOfWork.Currency.GetByIdAsync(request.Id);
        if (currency == null)
            return Result.Failure(new Error("Currency.NotFound", "Currency not found."));

        await _unitOfWork.Currency.DeleteAsync(request.Id);
        await _unitOfWork.SaveChangesAsync();

        return Result.Success("Currency deleted successfully.");
    }
}
