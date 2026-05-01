using Application.Abstractions.Messaging;
using Application.Features.TaxType.Queries.Get;
using AutoMapper;
using Domain.DTO.UnitMeasurement;
using Domain.Interfaces;
using Domain.Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Features.UnitMeasurement.Queries.Get;

internal sealed class GetUnitMeasurementByIdHandler : IQueryHandler<GetUnitMeasurementByIdQuery, UnitMeasurementDto>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;
    public GetUnitMeasurementByIdHandler(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<Result<UnitMeasurementDto>> Handle(GetUnitMeasurementByIdQuery request, CancellationToken cancellationToken)
    {
        var organization = await _unitOfWork.UnitMeasurement.GetByIdAsync(request.Id);
        if (organization == null)
            return Result.Failure<UnitMeasurementDto>(new Error("UnitMeasurement.NotFound", "UnitMeasurement not found."));

        var unitmeasurementDto = _mapper.Map<UnitMeasurementDto>(organization);
        return Result.Success(unitmeasurementDto, "UnitMeasurement retrieved successfully.");
    }
}
