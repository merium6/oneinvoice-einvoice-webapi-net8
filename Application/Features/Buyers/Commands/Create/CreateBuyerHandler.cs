using Application.Abstractions.Messaging;
using Domain.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Features.Buyers.Commands.Create
{
    internal class CreateBuyerHandler : ICommandHandler<CreateNewBuyerCommand>
    {
        private readonly IUnitOfWork _unitOfWork;

        public CreateBuyerHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<Result> Handle(CreateNewBuyerCommand request, CancellationToken cancellationToken)
        {
            // Create Address First
            var address = new Domain.Entities.Address(
                request.Address.Address1,
                request.Address.Address2 ?? "",
                request.Address.Address3 ?? "",
                request.Address.PostalZone,
                request.Address.CityName,
                request.Address.StateId,
                request.Address.CountryId
            );

            await _unitOfWork.Address.AddAsync(address);
            await _unitOfWork.SaveChangesAsync();

            var buyer = new Domain.Entities.Buyer(
              request.Name,
              request.TIN,
              request.IdentificationNumber,
              request.IDType,
              request.SSTRegistrationNumber,
              request.Email,
              address.Id,
              request.ContactNumber
            );

            await _unitOfWork.Buyers.AddAsync(buyer);
            await _unitOfWork.SaveChangesAsync();

            return Result.Success(buyer.Id, "buyer created successfully.");
        }
    
    }
}
