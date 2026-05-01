using Application.Abstractions.Messaging;
using Application.Features.ClassificationCode.Commands.Create;
using Domain.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Features.Currency.Commands.Create;

internal sealed class CreateCurrencyHandler : ICommandHandler<CreateCurrencyCommand>
{
    private readonly IUnitOfWork _unitOfWork;

    public CreateCurrencyHandler(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<Result> Handle(CreateCurrencyCommand request, CancellationToken cancellationToken)
    {
        try
        {
            var currencyCode = new Domain.Entities.CurrencyCode(
            request.code,
            request.name,
            request.symbol
        );

            await _unitOfWork.Currency.AddAsync(currencyCode);
            await _unitOfWork.SaveChangesAsync();

            return Result.Success(currencyCode.Id, "currency created successfully.");
        }
        catch (Exception ex)
        {

            throw;
        }

    }
}
