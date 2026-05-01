using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Features.UnitMeasurement.Commands.Update;

public sealed class UpdateUnitMeasurementValidator : AbstractValidator<UpdateUnitMeasurementCommand>
{
    public UpdateUnitMeasurementValidator()
    {
        RuleFor(x => x.Id)
            .GreaterThan(0).WithMessage("Invalid ID.");

        RuleFor(x => x.code)
                .NotEmpty().WithMessage("code is required")
                .MaximumLength(50).WithMessage("Code name can not exceed 50 characters");

        RuleFor(x => x.name)
            .NotEmpty().WithMessage("Name is required")
            .MaximumLength(250).WithMessage("Name can not exceed 250 characters");

        RuleFor(x => x.description)
            .MaximumLength(250).WithMessage("Description can not exceed 250 characters");
    }
}
