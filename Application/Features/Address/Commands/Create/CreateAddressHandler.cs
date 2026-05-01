using Application.Abstractions.Messaging;
using Application.Features.ClassificationCode.Commands.Create;
using Domain.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Features.Address.Commands.Create;

internal sealed class CreateAddressHandler : ICommandHandler<CreateAddressCommand>
{
    private readonly IUnitOfWork _unitOfWork;

    public CreateAddressHandler(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<Result> Handle(CreateAddressCommand request, CancellationToken cancellationToken)
    {
        try
        {
            var address = new Domain.Entities.Address(
            request.address1,
            request.address2,
            request.address3,
            request.postalZone,
            request.cityName,
            request.stateId,
            request.countryId
        );

            await _unitOfWork.Address.AddAsync(address);
            await _unitOfWork.SaveChangesAsync();

            return Result.Success(address.Id, "Address created successfully.");
        }
        catch (Exception ex)
        {

            throw;
        }

    }
}
