using Application.Abstractions.Messaging;
using Domain.DTO.UnitMeasurement;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Features.UnitMeasurement.Queries.Get;

public sealed record GetUnitMeasurementByIdQuery(int Id) : IQuery<UnitMeasurementDto>;
