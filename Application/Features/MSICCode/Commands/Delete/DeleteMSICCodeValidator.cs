using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Features.MSICCode.Commands.Delete;
public sealed class DeleteMSICCodeValidator : AbstractValidator<DeleteMSICCodeCommand>
{
    public DeleteMSICCodeValidator()
    {
        RuleFor(x => x.Id)
            .NotEmpty().WithMessage("MSIC Code ID is required.");
    }
}