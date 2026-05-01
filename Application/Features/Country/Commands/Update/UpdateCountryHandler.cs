using Application.Abstractions.Messaging;
using Application.Features.ClassificationCode.Commands.Update;
using Domain.Interfaces;
using Domain.Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Features.Country.Commands.Update;

internal sealed class UpdateCountryHandler : ICommandHandler<UpdateCountryCommand>
{
    private readonly IUnitOfWork _unitOfWork;

    public UpdateCountryHandler(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<Result> Handle(UpdateCountryCommand request, CancellationToken cancellationToken)
    {
        var country = await _unitOfWork.Countries.GetByIdAsync(request.Id);
        if (country == null)
            return Result.Failure(new Error("country.NotFound", "country not found."));

        // ✅ Use entity's update method
        country.Update(request.code, request.name, request.dialingCode);

        _unitOfWork.Countries.Update(country);
        await _unitOfWork.SaveChangesAsync();

        return Result.Success("Country updated successfully.");
    }
}
