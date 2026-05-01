using Application.Abstractions.Messaging;
using Domain.Interfaces;
using Domain.Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Features.Buyers.Commands.Delete
{
    internal class DeleteBuyerByTaxAndRegNumberHandler : ICommandHandler<DeleteBuyerByTaxAndRegNumberCommand>
    {
        private readonly IUnitOfWork _unitOfWork;

        public DeleteBuyerByTaxAndRegNumberHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<Result> Handle(DeleteBuyerByTaxAndRegNumberCommand request, CancellationToken cancellationToken)
        {
            var Buyer = await _unitOfWork.Buyers.GetByTaxAndRegNumber(request.TaxNumber, request.RegistrationNumber);
            if (Buyer == null) {
                return Result.Failure<Domain.Entities.Buyer>(new Error("Buyer.NotFound","Buyer Not Found"));
            }
            await _unitOfWork.Buyers.DeleteByTaxAndRegNumber(request.TaxNumber, request.RegistrationNumber);
            await _unitOfWork.SaveChangesAsync();
            return Result.Success("Buyer deleted successfully.");
        }
    }
}
