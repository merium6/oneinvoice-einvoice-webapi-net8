using Application.Abstractions.Messaging;
using Domain.Entities;
using Domain.Interfaces;
using Domain.Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace Application.Features.Buyers.Commands.Update
{
    internal class UpdateBuyerHandler : ICommandHandler<UpdatedBuyerCommand>
    {
        private readonly IUnitOfWork _unitOfWork;

        public UpdateBuyerHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<Result> Handle(UpdatedBuyerCommand request, CancellationToken cancellationToken)
        {
            var Buyer = await _unitOfWork.Buyers.GetByIdAsync(request.Id);
            if (Buyer == null)
                return Result.Failure(new Error("Buyer.NotFound", "Buyer not found."));

            // Fetch and update the associated address
            var address = await _unitOfWork.Address.GetByIdAsync(Buyer.AddressId);
            if (address == null)
                return Result.Failure(new Error("Address.NotFound", "Address not found."));

            address.Update(
            request.Address.Address1,
            request.Address.Address2 ?? "",
            request.Address.Address3 ?? "",
            request.Address.PostalZone,
            request.Address.CityName,
            request.Address.StateId,
            request.Address.CountryId
            );

            _unitOfWork.Address.Update(address);

            // Use the entity method to update values
            Buyer.UpdateDetails(
                request.Name,
         request.TIN,
         request.IdentificationNumber,
         request.IDType,
         request.SSTRegistrationNumber,
         request.Email,
         request.AddressId,
        request.ContactNumber
            );

            _unitOfWork.Buyers.Update(Buyer);
            await _unitOfWork.SaveChangesAsync();

            return Result.Success("buyer updated successfully.");
        }
    }
}
