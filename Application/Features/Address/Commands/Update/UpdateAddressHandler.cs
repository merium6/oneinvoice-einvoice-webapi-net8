using Application.Abstractions.Messaging;
using Application.Features.ClassificationCode.Commands.Update;
using Domain.Interfaces;
using Domain.Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Features.Address.Commands.Update;

internal sealed class UpdateAddressHandler : ICommandHandler<UpdateAddressCommand>
{
    private readonly IUnitOfWork _unitOfWork;

    public UpdateAddressHandler(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<Result> Handle(UpdateAddressCommand request, CancellationToken cancellationToken)
    {
        var address = await _unitOfWork.Address.GetByIdAsync(request.Id);
        if (address == null)
            return Result.Failure(new Error("Address.NotFound", "Address not found."));

        // ✅ Use entity's update method
        address.Update(request.address1, request.address2, request.address3, request.postalZone, request.cityName, request.stateId, request.countryId);

        _unitOfWork.Address.Update(address);
        await _unitOfWork.SaveChangesAsync();

        return Result.Success("Address updated successfully.");
    }
}
