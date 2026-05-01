using Application.Abstractions.Messaging;
using Application.Features.TaxType.Commands.Create;
using Domain.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Features.UnitMeasurement.Commands.Create;
 
internal sealed class CreateUnitMeasurementHandler : ICommandHandler<CreateUnitMeasurementCommand>
{
    private readonly IUnitOfWork _unitOfWork;
    public CreateUnitMeasurementHandler(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }
    public async Task<Result> Handle(CreateUnitMeasurementCommand request, CancellationToken cancellationToken)
    {
        try
        {
            var unitMeasurement = new Domain.Entities.UnitMeasurement(
            request.name,
            request.code,
            request.description
        );

            await _unitOfWork.UnitMeasurement.AddAsync(unitMeasurement);
            await _unitOfWork.SaveChangesAsync();

            return Result.Success(unitMeasurement.Id, "Unit measurement created successfully.");
        }
        catch (Exception ex)
        {

            throw;
        }

    }
}
