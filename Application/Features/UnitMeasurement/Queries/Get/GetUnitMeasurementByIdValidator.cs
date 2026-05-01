using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Features.UnitMeasurement.Queries.Get;

public sealed class GetUnitMeasurementByIdValidator : AbstractValidator<GetUnitMeasurementByIdQuery>
{
    public GetUnitMeasurementByIdValidator()
    {
        RuleFor(x => x.Id)
                .GreaterThan(0).WithMessage("Invalid ID.");
    }
}
