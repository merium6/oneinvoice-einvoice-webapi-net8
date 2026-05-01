using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Features.UnitMeasurement.Commands.Delete;

public sealed class DeleteUnitMeasurementValidator : AbstractValidator<DeleteUnitMeasurementCommand>
{
    public DeleteUnitMeasurementValidator()
    {
        RuleFor(x => x.Id)
            .GreaterThan(0).WithMessage("Invalid ID");
    }
}
