using Application.Abstractions.Messaging;
using Domain.DTO.UnitMeasurement;
using Domain.Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Features.UnitMeasurement.Queries.Get;

public sealed record GetAllUnitMeasurementsQuery(PaginationFilter Filter) : IQuery<PagedResult<UnitMeasurementDto>>;
