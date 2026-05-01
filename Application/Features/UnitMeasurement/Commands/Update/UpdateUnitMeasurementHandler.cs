using Application.Abstractions.Messaging;
using Application.Features.TaxType.Commands.Update;
using Domain.Interfaces;
using Domain.Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Features.UnitMeasurement.Commands.Update;

internal sealed class UpdateUnitMeasurementHandler : ICommandHandler<UpdateUnitMeasurementCommand>
{
    private readonly IUnitOfWork _unitOfWork;

    public UpdateUnitMeasurementHandler(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<Result> Handle(UpdateUnitMeasurementCommand request, CancellationToken cancellationToken)
    {
        try
        {
            var unitMeasurement = await _unitOfWork.UnitMeasurement.GetByIdAsync(request.Id);
            if (unitMeasurement == null)
                return Result.Failure(new Error("unitMeasurement.NotFound", "Unit measurement not found."));

            // ✅ Use entity's update method
            unitMeasurement.Update(request.code, request.name, request.description);

            _unitOfWork.UnitMeasurement.Update(unitMeasurement);
            await _unitOfWork.SaveChangesAsync();

            return Result.Success("Unit measurement updated successfully.");
        }
        catch (Exception)
        {

            throw;
        }

    }
}
