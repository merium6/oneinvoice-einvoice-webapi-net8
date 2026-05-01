using Application.Abstractions.Messaging;
using Application.Features.TaxType.Commands.Delete;
using Domain.Interfaces;
using Domain.Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Features.UnitMeasurement.Commands.Delete;

internal sealed class DeleteUnitMeasurementHandler : ICommandHandler<DeleteUnitMeasurementCommand>
{
    private readonly IUnitOfWork _unitOfWork;

    public DeleteUnitMeasurementHandler(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<Result> Handle(DeleteUnitMeasurementCommand request, CancellationToken cancellationToken)
    {
        var unitMeasurement = await _unitOfWork.UnitMeasurement.GetByIdAsync(request.Id);
        if (unitMeasurement == null)
            return Result.Failure(new Error("unitMeasurement.NotFound", "Unit measurement not found."));

        await _unitOfWork.UnitMeasurement.DeleteAsync(request.Id);
        await _unitOfWork.SaveChangesAsync();

        return Result.Success("Unit measurement deleted successfully.");
    }
}
