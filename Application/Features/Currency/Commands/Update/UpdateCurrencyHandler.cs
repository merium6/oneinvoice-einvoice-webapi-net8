using Application.Abstractions.Messaging;
using Application.Features.ClassificationCode.Commands.Update;
using Domain.Interfaces;
using Domain.Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Features.Currency.Commands.Update
{
    public sealed class UpdateCurrencyHandler : ICommandHandler<UpdateCurrencyCommand>
    {
        private readonly IUnitOfWork _unitOfWork;

        public UpdateCurrencyHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<Result> Handle(UpdateCurrencyCommand request, CancellationToken cancellationToken)
        {
            var currencyCode = await _unitOfWork.Currency.GetByIdAsync(request.Id);
            if (currencyCode == null)
                return Result.Failure(new Error("Currency.NotFound", "Currency not found."));

            // ✅ Use entity's update method
            currencyCode.Update(request.code, request.name, request.symbol);

            _unitOfWork.Currency.Update(currencyCode);
            await _unitOfWork.SaveChangesAsync();

            return Result.Success("Currency updated successfully.");
        }
    }
}
